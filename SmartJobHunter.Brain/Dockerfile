# Використовуємо стабільну версію Python на базі Debian 12 (bookworm)
FROM python:3.11-slim-bookworm

# Налаштування середовища (використовуємо правильний синтаксис ключ=значення)
ENV PYTHONDONTWRITEBYTECODE=1
ENV PYTHONUNBUFFERED=1
ENV TRANSFORMERS_CACHE=/app/data/models

# Встановлюємо лише базові системні утиліти для збірки
RUN apt-get update && apt-get install -y --no-install-recommends \
    build-essential \
    curl \
    && rm -rf /var/lib/apt/lists/*

WORKDIR /app

# Оптимізація кешування pip: спочатку копіюємо лише requirements
COPY requirements.txt .
RUN pip install --no-cache-dir -r requirements.txt

# Встановлюємо Playwright та його залежності. 
# Завдяки версії bookworm, прапорець --with-deps встановить усе автоматично.
RUN playwright install chromium --with-deps

# Попереднє завантаження ML-моделі в образ, щоб уникнути затримок при старті
RUN python -c "from sentence_transformers import SentenceTransformer; SentenceTransformer('all-MiniLM-L6-v2')"

# Копіюємо решту коду
COPY . .

# Створюємо папки для даних
RUN mkdir -p data/chroma_db data/models

EXPOSE 8000

CMD ["python", "main.py"]