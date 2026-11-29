import logging
import uvicorn
import asyncio
import urllib.parse
import re
from fastapi import FastAPI
from pydantic import BaseModel
from typing import List, Optional
import chromadb

from chromadb.utils import embedding_functions
from trafilatura import extract
from playwright.async_api import async_playwright, BrowserContext

logging.basicConfig(level=logging.INFO, format="%(asctime)s - %(levelname)s - %(message)s")
logger = logging.getLogger(__name__)

app = FastAPI(title="SmartJob Hunter Brain", version="2.4.0")

# Ініціалізація векторної бази
embedding_model = embedding_functions.SentenceTransformerEmbeddingFunction(model_name="all-MiniLM-L6-v2")
chroma_client = chromadb.PersistentClient(path="./data/chroma_db")
collection = chroma_client.get_or_create_collection(name="user_skills", embedding_function=embedding_model)

# Обмеження одночасних запитів для Playwright
semaphore = asyncio.Semaphore(3)

class MatchResponse(BaseModel):
    job_title: Optional[str] = "N/A"
    company: Optional[str] = "Unknown"
    location: Optional[str] = "Remote / Not specified"
    url: str
    description: Optional[str] = ""
    match_score: float = 0.0
    found_concepts: List[str] = []

class SkillItem(BaseModel):
    name: str
    weight: int

class ProfileUpdate(BaseModel):
    user_id: str
    skills: List[SkillItem]

class JobSearchQuery(BaseModel):
    keyword: str
    location: Optional[str] = ""
    limit: int = 5

async def get_links_from_dou(context: BrowserContext, keyword: str, location: str, limit: int):
    search_term = f"{keyword} {location}".strip()
    encoded_keyword = urllib.parse.quote_plus(search_term)
    url = f"https://jobs.dou.ua/vacancies/?search={encoded_keyword}"
    
    links = []
    page = await context.new_page()
    try:
        logger.info(f"Скрапінг DOU.ua: {url}")
        await page.goto(url, wait_until="domcontentloaded", timeout=30000)
        await asyncio.sleep(2) 
        
        # На DOU посилання на вакансії мають клас 'vt'
        elements = await page.query_selector_all("a.vt")
        
        for el in elements:
            href = await el.get_attribute("href")
            if href and "jobs.dou.ua/companies/" in href and "/vacancies/" in href:
                if href not in links:
                    links.append(href)
            
            if len(links) >= limit: 
                break 
    except Exception as e:
        logger.warning(f"Помилка отримання посилань з DOU.ua: {e}")
    finally:
        await page.close()
        
    return links

async def analyze_url(url: str, user_id: str, context: BrowserContext) -> Optional[MatchResponse]:
    async with semaphore:
        page = await context.new_page()
        try:
            await page.goto(url, wait_until="domcontentloaded", timeout=35000)
            
            # Парсинг заголовку
            page_title = "N/A"
            title_node = await page.query_selector(".b-vacancy h1")
            if title_node:
                page_title = (await title_node.inner_text()).strip()
            
            # Парсинг компанії
            company = "Unknown"
            company_node = await page.query_selector(".l-n")
            if company_node:
                company = (await company_node.inner_text()).strip()

            content = await page.content()
            text = extract(content) or await page.evaluate("document.body.innerText")
            text_lower = text.lower()
            
            # Отримуємо профіль користувача з ChromaDB
            user_profile = collection.get(where={"user_id": user_id})
            
            score = 0.0
            total_w = 0.0
            concepts = []
            
            if user_profile and user_profile['documents']:
                for skill_name, metadata in zip(user_profile['documents'], user_profile['metadatas']):
                    weight = metadata.get('weight', 1)
                    total_w += weight
                    
                    # Шукаємо навичку в тексті як ціле слово
                    pattern = r'\b' + re.escape(skill_name.lower()) + r'\b'
                    if re.search(pattern, text_lower):
                        score += weight
                        concepts.append(skill_name)
            
            # Формула розрахунку відсотка збігу
            final_score = round((score / total_w) * 100, 2) if total_w > 0 else 0.0
            
            if final_score < 5.0: 
                return None

            return MatchResponse(
                job_title=page_title,
                company=company,
                url=url,
                description=text[:500] + "...",
                match_score=final_score,
                found_concepts=list(set(concepts))
            )
        except Exception as e:
            logger.error(f"Помилка аналізу {url}: {e}")
            return None
        finally:
            await page.close()

@app.post("/search", response_model=List[MatchResponse])
async def search_jobs(request: JobSearchQuery, user_id: str = "default_user"):
    async with async_playwright() as p:
        # Запускаємо браузер один раз для всього запиту
        browser = await p.chromium.launch(headless=True)
        context = await browser.new_context(
            user_agent="Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/122.0.0.0 Safari/537.36",
            viewport={'width': 1920, 'height': 1080}
        )
        
        raw_urls = await get_links_from_dou(context, request.keyword, request.location, request.limit)
        
        if not raw_urls: 
            await browser.close()
            return []
        
        tasks = [analyze_url(url, user_id, context) for url in raw_urls]
        results = await asyncio.gather(*tasks)
        
        await browser.close()
        
        valid_results = [r for r in results if r is not None]
        sorted_results = sorted(valid_results, key=lambda x: x.match_score, reverse=True)
        
        return sorted_results[:request.limit]

@app.post("/profile/update")
async def update_profile(data: ProfileUpdate):
    try: 
        collection.delete(where={"user_id": data.user_id})
    except: 
        pass
    if data.skills:
        collection.add(
            ids=[f"{data.user_id}_{s.name}" for s in data.skills],
            documents=[s.name for s in data.skills],
            metadatas=[{"user_id": data.user_id, "weight": s.weight} for s in data.skills]
        )
    return {"status": "success"}

if __name__ == "__main__":
    uvicorn.run(app, host="0.0.0.0", port=8000)