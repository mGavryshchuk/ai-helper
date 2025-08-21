# Використовуємо Python 3.10
FROM python:3.10

# Створюємо директорію для нашої програми
WORKDIR /app

# Копіюємо код програми
COPY . /app/

# Встановлюємо залежності
RUN pip install --upgrade pip
RUN pip install fastapi uvicorn strands-agents>=1.0

# Запускаємо FastAPI додаток у `strands`
EXPOSE 5000
CMD ["uvicorn", "strands_server:app", "--host", "0.0.0.0", "--port", "5000"]

