"""Run with Python 3 from any directory. No Unity installation is required."""
from pathlib import Path
import re

root = Path(__file__).resolve().parents[1]
assets = root / "Assets"
def read(file):
    return file.read_text(encoding="utf-8-sig")
def guid(file):
    return re.search(r"^guid: ([0-9a-f]{32})", read(Path(str(file) + ".meta")), re.M)[1]

scene = read(assets / "Scenes/SampleScene.unity")
scripts = assets / "Scripts"
prefabs = assets / "Items/Balloon Prefabs"
registered = {guid(f.with_suffix("")): f.with_suffix("") for f in assets.rglob("*.meta")}
spawn = scene.split("  spawnPoints:\n")[1].split("  balloons:\n")[0]
assert len(re.findall(r"- \{fileID: [^0]\d*\}", spawn)) == 20
order = re.findall(r"guid: ([0-9a-f]{32})", scene.split("  balloons:\n")[1].split("---")[0])
assert len(order) == 10

for script in ["SpawnScript", "BalloonScript", "ShootScript", "TimerScript"]:
    file = scripts / (script + ".cs")
    assert "class " + script in read(file)
    if script != "BalloonScript":
        assert guid(file) in scene, script
for button in ["prac", "RestartGame"]:
    assert "m_MethodName: " + button in scene

scoring = read(scripts / "ShootScript.cs")
models = set()
for i, key in enumerate(order, 1):
    prefab = prefabs / f"{i}.prefab"
    assert key == guid(prefab), i
    data = read(prefab)
    assert "BoxCollider:" in data and guid(scripts / "BalloonScript.cs") in data
    assert f'== "{i}(Clone)"' in scoring and f"selectedNumber == {i})" in scoring
    model_id = re.search(r"m_SourcePrefab: \{.*?guid: ([0-9a-f]{32})", data)[1]
    model = registered[model_id]
    assert model.suffix == ".fbx" and model.is_file()
    models.add(model)
    mat_id = re.search(r"fileID: 2100000, guid: ([0-9a-f]{32})", data)[1]
    mat = read(registered[mat_id])
    texture_id = re.search(r"fileID: 2800000, guid: ([0-9a-f]{32})", mat)[1]
    assert registered[texture_id].is_file()
assert len(models) == 10
assert "selectedNumber == 11" in read(scripts / "TimerScript.cs")
print("Verified 10 numbered prefabs and models, 20 spawns, scene bindings and scoring order.")

