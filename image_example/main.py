
from fastapi import FastAPI
import uvicorn


app = FastAPI()

@app.get("/")
def hello():
    return "Hello Luc"

if __name__ == "__main__":
    uvicorn.run(app=app, host="0.0.0.0", port=8000)