from fastapi import APIRouter, Depends, HTTPException
from sqlalchemy.orm import Session
from app import crud, schemas
from app.core.database import get_db

router = APIRouter()

@router.post("/wards/", response_model=schemas.Ward)
def create_ward(ward: schemas.WardCreate, db: Session = Depends(get_db)):
    db_ward = crud.get_ward_by_number(db, ward_number=ward.ward_number)
    if db_ward:
        raise HTTPException(status_code=400, detail="Ward with this number already exists")
    return crud.create_ward(db=db, **ward.dict())

@router.get("/wards/", response_model=list[schemas.Ward])
def read_wards(skip: int = 0, limit: int = 100, db: Session = Depends(get_db)):
    wards = crud.get_wards(db, skip=skip, limit=limit)
    return wards

@router.get("/wards/{ward_id}", response_model=schemas.Ward)
def read_ward(ward_id: int, db: Session = Depends(get_db)):
    db_ward = crud.get_ward(db, ward_id=ward_id)
    if db_ward is None:
        raise HTTPException(status_code=404, detail="Ward not found")
    return db_ward
