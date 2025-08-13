from sqlalchemy.orm import Session
from app.models import User, Patient, Ward, Note, AuditLog
from datetime import datetime

# User CRUD
def get_user(db: Session, user_id: int):
    return db.query(User).filter(User.id == user_id).first()

def get_user_by_username(db: Session, username: str):
    return db.query(User).filter(User.username == username).first()

def create_user(db: Session, username: str, hashed_password: str, role: str = "user"):
    db_user = User(username=username, hashed_password=hashed_password, role=role)
    db.add(db_user)
    db.commit()
    db.refresh(db_user)
    return db_user

# Patient CRUD
def get_patient(db: Session, patient_id: int):
    return db.query(Patient).filter(Patient.id == patient_id).first()

def get_patient_by_hospital_id(db: Session, hospital_id: str):
    return db.query(Patient).filter(Patient.hospital_id == hospital_id).first()

def get_patients(db: Session, skip: int = 0, limit: int = 100):
    return db.query(Patient).offset(skip).limit(limit).all()

def create_patient(db: Session, hospital_id: str, name: str, dob: str, current_ward: str):
    db_patient = Patient(hospital_id=hospital_id, name=name, dob=dob, current_ward=current_ward)
    db.add(db_patient)
    db.commit()
    db.refresh(db_patient)
    return db_patient

# Ward CRUD
def get_ward(db: Session, ward_id: int):
    return db.query(Ward).filter(Ward.id == ward_id).first()

def get_ward_by_number(db: Session, ward_number: str):
    return db.query(Ward).filter(Ward.ward_number == ward_number).first()

def get_wards(db: Session, skip: int = 0, limit: int = 100):
    return db.query(Ward).offset(skip).limit(limit).all()

def create_ward(db: Session, ward_number: str, display_name: str):
    db_ward = Ward(ward_number=ward_number, display_name=display_name)
    db.add(db_ward)
    db.commit()
    db.refresh(db_ward)
    return db_ward

# Note CRUD
def get_note(db: Session, note_id: int):
    return db.query(Note).filter(Note.id == note_id).first()

def get_notes_by_patient(db: Session, patient_id: int, skip: int = 0, limit: int = 100):
    return db.query(Note).filter(Note.patient_id == patient_id).offset(skip).limit(limit).all()

def create_note(db: Session, patient_id: int, owner_id: int, staff_name: str, note_text: str, ward_id: str, is_pdf_note: bool = False):
    db_note = Note(patient_id=patient_id, owner_id=owner_id, staff_name=staff_name, note_text=note_text, ward_id=ward_id, is_pdf_note=is_pdf_note)
    db.add(db_note)
    db.commit()
    db.refresh(db_note)
    return db_note

# AuditLog CRUD
def create_audit_log(db: Session, user_id: int, username: str, action: str, patient_id: str = None):
    db_audit_log = AuditLog(user_id=user_id, username=username, action=action, patient_id=patient_id)
    db.add(db_audit_log)
    db.commit()
    db.refresh(db_audit_log)
    return db_audit_log
