from fastapi import FastAPI

app = FastAPI(
    title="My FastAPI Project",
    version="1.0.0"
)

@app.get("/")
def root():
    return {"message": "Hello FastAPI"}