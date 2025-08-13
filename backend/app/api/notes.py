from fastapi import APIRouter, Depends, HTTPException
from sqlalchemy.orm import Session
from app import crud, schemas
from app.core.database import get_db

router = APIRouter()

@router.post("/notes/", response_model=schemas.Note)
def create_note(note: schemas.NoteCreate, db: Session = Depends(get_db)):
    return crud.create_note(db=db, **note.dict())

@router.get("/notes/patient/{patient_id}", response_model=list[schemas.Note])
def read_notes_by_patient(patient_id: int, skip: int = 0, limit: int = 100, db: Session = Depends(get_db)):
    notes = crud.get_notes_by_patient(db, patient_id=patient_id, skip=skip, limit=limit)
    return notes

@router.get("/notes/{note_id}", response_model=schemas.Note)
def read_note(note_id: int, db: Session = Depends(get_db)):
    db_note = crud.get_note(db, note_id=note_id)
    if db_note is None:
        raise HTTPException(status_code=404, detail="Note not found")
    return db_note
