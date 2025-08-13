from fastapi import FastAPI
from app.models import Base
from app.core.database import engine
from app.api import patients, wards, notes, users

app = FastAPI()

@app.on_event("startup")
async def startup_event():
    Base.metadata.create_all(bind=engine)

app.include_router(patients.router, prefix="/api", tags=["patients"])
app.include_router(wards.router, prefix="/api", tags=["wards"])
app.include_router(notes.router, prefix="/api", tags=["notes"])
app.include_router(users.router, prefix="/api", tags=["users"])

@app.get("/")
async def read_root():
    return {"message": "Welcome to the Care Notes API!"}