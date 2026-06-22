FROM python:3.10-slim

WORKDIR /app

RUN apt-get update && apt-get install -y --no-install-recommends \
    build-essential \
    && rm -rf /var/lib/apt/lists/*

# Extractor dependencies (matching the prediction service/chatbot)
RUN pip install --no-cache-dir \
    pandas>=2.0 \
    numpy>=1.26 \
    scikit-learn>=1.3 \
    pdfplumber>=0.10 \
    joblib>=1.3

COPY . .

# Keep the container alive so we can execute `fiba_pipeline.py` jobs inside it
CMD ["tail", "-f", "/dev/null"]
