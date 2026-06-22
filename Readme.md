Face Recognition Service
Plug-and-Play AI Biometric Identity Service — ArcFace + ONNX Runtime + FastAPI

Overview
The  Face Recognition Service is a CPU-optimized, plug-and-play biometric identity microservice solving two core hospital problems:

Duplicate patient registration — detects if a patient being enrolled already exists using face similarity matching

Contactless patient verification — identifies a returning patient by face without requiring a card or ID

The service is fully decoupled from  — it exposes a clean HTTP API that any .NET service, mobile app, or frontend can call without touching the recognition engine.

text
Any .NET Service / Frontend
        │
        │  POST /enroll   →  Register patient face
        │  POST /search   →  Find patient by face
        │  GET  /health   →  Health check
        ▼
[ Face Recognition Service]   ← This Repo (Python / FastAPI)
        │
        ├── SCRFD ONNX Model       ← Face Detection
        ├── ArcFace ResNet-50      ← 512-dim Embedding
        ▼
[MongoDB]  →  faceEncodings / faceMatchLogs / faceRecognitionConfig
How It Works
Enroll Pipeline
text
Input Image → SCRFD Face Detector (ONNX)
  │  Detects bounding box + 5 facial landmarks
  │  Rejects: no face OR multiple faces
  ▼
5-Point Landmark Affine Alignment  →  112×112 normalized face crop
  ▼
ArcFace ResNet-50 (ONNX)  →  512-dimensional L2-normalized float embedding
  ▼
MongoDB upsert → faceEncodings collection
Search Pipeline
text
Input Image → SCRFD → ArcFace → 512-dim query embedding
  ▼
Fetch all embeddings for businessLocationId from MongoDB
  ▼
Cosine Similarity: similarity = dot(query, stored) / (||query|| × ||stored||)
  ▼
similarity >= threshold (default 0.5) → Match found → return patientId
similarity <  threshold              → No match → patient is new
Prerequisites
1. Python 3.10 or 3.11
Download: https://www.python.org/downloads/ — ✅ Check "Add Python to PATH" during install.

2. ONNX Model Files (Download Separately — Not in Repo)
Model	Purpose	Download
det_10g.onnx	Face Detection (SCRFD 10G)	InsightFace SCRFD Releases
w600k_r50.onnx	Face Embedding (ArcFace ResNet-50)	InsightFace Model Zoo
Place both in the models/ folder:

text
.FaceRecognitionService/
    models/
        det_10g.onnx
        w600k_r50.onnx
    main.py
    requirements.txt
3. MongoDB 6.0+
Download: https://www.mongodb.com/try/download/community — Default: mongodb://localhost:27017

4. Visual C++ Redistributable (Windows only — required for ONNX Runtime)
Download: https://aka.ms/vs/17/release/vc_redist.x64.exe

Installation
powershell
# Clone
git clone https://github.com/YOUR_USERNAME/.FaceRecognitionService.git
cd .FaceRecognitionService

# Create and activate virtual environment
python -m venv venv
.\venv\Scripts\Activate.ps1

# Install dependencies
pip install -r requirements.txt

# Place model files in models/ folder (see Prerequisites above)
requirements.txt
text
fastapi==0.110.0
uvicorn==0.29.0
onnxruntime==1.17.3
opencv-python-headless==4.9.0.80
numpy==1.26.4
pymongo==4.6.3
python-multipart==0.0.9
Pillow==10.3.0
scipy==1.13.0
Configuration (config.py)
python
MONGO_URI         = "mongodb://localhost:27017"
MONGO_DB          = "_patient"

DETECTOR_MODEL    = "models/det_10g.onnx"
RECOGNIZER_MODEL  = "models/w600k_r50.onnx"

DEFAULT_THRESHOLD = 0.5    # Cosine similarity — recommended range: 0.45–0.55

HOST = "0.0.0.0"
PORT = 5050
Running the Service
powershell
.\venv\Scripts\Activate.ps1

uvicorn main:app --host 0.0.0.0 --port 5050 --reload

# Expected:
# INFO: Uvicorn running on http://0.0.0.0:5050

# Health check:
Invoke-RestMethod -Uri "http://localhost:5050/health"
# { "status": "ok", "models_loaded": true }
API Reference
GET /health
json
{ "status": "ok", "models_loaded": true }
POST /enroll
Request: multipart/form-data

Field	Type	Required	Description
patient_id	string	✅	Patient UHID
business_location_id	string	✅	Hospital location
image	file	✅	JPG/PNG, single face only
Success:

json
{ "status": true, "message": "Face enrolled successfully", "patient_id": "RH-00012345", "face_id": "64f3a2b1c..." }
Errors:

json
{ "status": false, "message": "No face detected in the image" }
{ "status": false, "message": "Multiple faces detected. Please provide a single-face image." }
{ "status": false, "message": "Face already enrolled for this patient" }
POST /search
Request: multipart/form-data

Field	Type	Required	Description
business_location_id	string	✅	Location to search within
image	file	✅	JPG/PNG, single face only
Match found:

json
{ "status": true, "matched": true, "patient_id": "RH-00012345", "similarity": 0.87, "message": "Patient identified" }
No match:

json
{ "status": true, "matched": false, "similarity": 0.31, "message": "No matching patient found" }
DELETE /unenroll
Request: application/json

json
{ "patient_id": "RH-00012345", "business_location_id": "LOC-001" }
MongoDB Collections
faceEncodings
json
{
  "patientId": "RH-00012345",
  "businessLocationId": "LOC-001",
  "encoding": "BinData — 512 floats as bytes (Buffer.BlockCopy compatible)",
  "isActive": true,
  "enrolledOn": "ISODate",
  "updatedOn": "ISODate"
}
faceMatchLogs
json
{
  "correlationId": "uuid",
  "businessLocationId": "LOC-001",
  "matchedPatientId": "RH-00012345",
  "similarity": 0.87,
  "matched": true,
  "requestedOn": "ISODate"
}
faceRecognitionConfig
json
{
  "businessLocationId": "LOC-001",
  "threshold": 0.50,
  "isEnabled": true,
  "updatedOn": "ISODate"
}
Deploy as Windows Service (Production)
powershell
$nssm   = "C:\Tools\nssm\nssm.exe"
$python = "C:\\FaceService\venv\Scripts\python.exe"

& $nssm install "-FaceService" $python "-m uvicorn main:app --host 0.0.0.0 --port 5050"
& $nssm set "-FaceService" AppDirectory "C:\\FaceService"
& $nssm set "-FaceService" Description " Face Recognition Service (FastAPI + ArcFace)"
& $nssm set "-FaceService" Start SERVICE_AUTO_START
& $nssm set "-FaceService" AppStdout "C:\\Logs\faceservice-stdout.log"
& $nssm set "-FaceService" AppStderr "C:\\Logs\faceservice-stderr.log"

Start-Service "-FaceService"

# Open firewall if calling from another machine
New-NetFirewallRule -DisplayName " Face Service" -Direction Inbound -Protocol TCP -LocalPort 5050 -Action Allow
.NET Integration (C# Example)
csharp
// Enroll
var form = new MultipartFormDataContent();
form.Add(new StringContent(patientId),         "patient_id");
form.Add(new StringContent(businessLocationId), "business_location_id");
form.Add(new StreamContent(imageStream),        "image", "face.jpg");
var response = await _httpClient.PostAsync("http://localhost:5050/enroll", form);
var result   = await response.Content.ReadFromJsonAsync<FaceEnrollResponse>();

// Search
var searchForm = new MultipartFormDataContent();
searchForm.Add(new StringContent(businessLocationId), "business_location_id");
searchForm.Add(new StreamContent(imageStream),        "image", "face.jpg");
var searchResult = await _httpClient.PostAsync("http://localhost:5050/search", searchForm);
Troubleshooting
Problem	Fix
ONNX DLL error on Windows	Install VC++ Redistributable: https://aka.ms/vs/17/release/vc_redist.x64.exe
No module named 'cv2'	pip install opencv-python-headless
MongoDB connection refused	Start-Service MongoDB or start mongod.exe manually
Model file not found	Ensure det_10g.onnx and w600k_r50.onnx are in models/ folder
First request slow (5-10s)	Normal — ONNX JIT-compiles model on first inference. Subsequent calls are fast.
Multiple faces error	Use a passport-style single-face image

text
External Dependencies (Not in This Repo)
Component	Download	Notes
det_10g.onnx (SCRFD)	InsightFace SCRFD	Place in models/
w600k_r50.onnx (ArcFace)	InsightFace Model Zoo	Place in models/
MongoDB 6.0+	https://www.mongodb.com/try/download/community	
Python 3.10/3.11	https://www.python.org/downloads/	Add to PATH
VC++ Redistributable	https://aka.ms/vs/17/release/vc_redist.x64.exe	Windows only

⚠️ Required: Add ApiResponse Model Before Running
The project uses a standard ApiResponse[T] wrapper class for all endpoint responses. This file may be missing from the repository. Create it manually before running the service, otherwise all endpoints will throw an import error on startup.
