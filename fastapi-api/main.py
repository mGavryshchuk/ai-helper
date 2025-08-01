import requests
from fastapi import FastAPI, HTTPException
from pydantic import BaseModel

app = FastAPI()

# URL для контейнера Strands
STRANDS_URL = "http://strands-container:5000/invoke_agent"

# Модель запиту
class AgentRequest(BaseModel):
    agent_name: str
    prompt: str

@app.post("/invoke_agent")
def invoke_agent(request: AgentRequest):
    """
    Відправляє запит через FastAPI до контейнера strands.
    """
    try:
        response = requests.post(
            STRANDS_URL,
            json={"agent_name": request.agent_name, "prompt": request.prompt}
        )
        response.raise_for_status()
        return response.json()
    except requests.exceptions.RequestException as e:
        raise HTTPException(status_code=500, detail=f"Error communicating with strands: {e}")
