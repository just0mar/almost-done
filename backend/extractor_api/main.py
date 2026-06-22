from fastapi import FastAPI, UploadFile, File, HTTPException
import tempfile
import os
from pathlib import Path
import traceback
from extractors import extract_from_box_score_pdf
import uvicorn

app = FastAPI(title="FIBA Extractor API")

def safe_int(val):
    if val is None:
        return None
    try:
        return int(val)
    except (ValueError, TypeError):
        return None

def map_player(p: dict) -> dict:
    return {
        "granularity": "game_player",
        "rowType": "player",
        "sourceFile": p.get("Source_File", ""),
        "gameDate": p.get("Match_Date", ""),
        "teamCode": p.get("Team_Code", ""),
        "teamName": p.get("Team", ""),
        "opponentName": p.get("Opponent", ""),
        "playerNo": safe_int(p.get("No.")),
        "playerName": p.get("Name", ""),
        "min": p.get("MIN", ""),
        "twoPtMa": p.get("2PT_MA", ""),
        "threePtMa": p.get("3PT_MA", ""),
        "ftMa": p.get("FT_MA", ""),
        "or": safe_int(p.get("OR")),
        "dr": safe_int(p.get("DR")),
        "reb": safe_int(p.get("REB")),
        "ast": safe_int(p.get("AST")),
        "to": safe_int(p.get("TO")),
        "stl": safe_int(p.get("STL")),
        "blk": safe_int(p.get("BLK")),
        "pf": safe_int(p.get("PF")),
        "fd": safe_int(p.get("FD")),
        "eff": safe_int(p.get("EF")),
        "pts": safe_int(p.get("PTS")),
    }

@app.post("/extract")
async def extract_pdf(file: UploadFile = File(...)):
    if not file.filename.lower().endswith('.pdf'):
        raise HTTPException(status_code=400, detail="Only PDF files are supported")
    
    temp_pdf = None
    try:
        fd, temp_pdf = tempfile.mkstemp(suffix=".pdf")
        os.close(fd)
        
        with open(temp_pdf, "wb") as f:
            content = await file.read()
            f.write(content)
            
        result = extract_from_box_score_pdf(Path(temp_pdf))
        
        rows = []
        for p in result.player_rows:
            rows.append(map_player(p))
            
        return {
            "rows": rows,
            "count": len(rows)
        }
    except Exception as e:
        traceback.print_exc()
        raise HTTPException(status_code=500, detail=str(e))
    finally:
        if temp_pdf and os.path.exists(temp_pdf):
            try:
                os.remove(temp_pdf)
            except:
                pass

if __name__ == "__main__":
    uvicorn.run("main:app", host="0.0.0.0", port=8100, reload=False)
