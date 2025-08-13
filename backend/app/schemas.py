from pydantic import BaseModel
from datetime import datetime
from typing import Optional

class Token(BaseModel):
    access_token: str
    token_type: str

class UserBase(BaseModel):
    username: str

class UserCreate(UserBase):
    password: str
    role: Optional[str] = "user"

class User(UserBase):
    id: int
    is_active: bool
    role: str

    class Config:
        orm_mode = True

class PatientBase(BaseModel):
    hospital_id: str
    name: str
    dob: Optional[str] = None
    current_ward: str

class PatientCreate(PatientBase):
    pass

class Patient(PatientBase):
    id: int
    created_at: datetime
    updated_at: datetime
    is_active: bool

    class Config:
        orm_mode = True

class WardBase(BaseModel):
    ward_number: str
    display_name: str

class WardCreate(WardBase):
    pass

class Ward(WardBase):
    id: int
    last_updated: datetime
    created_at: datetime

    class Config:
        orm_mode = True

class NoteBase(BaseModel):
    staff_name: str
    note_text: str
    ward_id: str
    is_pdf_note: Optional[bool] = False

class NoteCreate(NoteBase):
    patient_id: int
    owner_id: int

class Note(NoteBase):
    id: int
    patient_id: int
    owner_id: int
    timestamp: datetime

    class Config:
        orm_mode = True

class AuditLogBase(BaseModel):
    username: str
    action: str
    patient_id: Optional[str] = None

class AuditLogCreate(AuditLogBase):
    user_id: int

class AuditLog(AuditLogBase):
    id: int
    user_id: int
    timestamp: datetime

    class Config:
        orm_mode = True