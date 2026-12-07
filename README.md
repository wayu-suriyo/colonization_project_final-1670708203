# TERRA INCOGNITA — Final Project (Colonization Strategy Game)

โปรเจกต์ Final เกมวางแผนยุคอาณานิคม **TERRA INCOGNITA** พัฒนาบน Unity `6000.5.9f1` จากฐานล่าสุด (`bu_colonization_demo`) พร้อมนำเข้า **Custom Assets ครบทุกหมวด (12/12 คะแนน)** และ **พัฒนาระบบ Production & Gameplay เพิ่มเติม (3/3 คะแนน)**

> **Unity Version:** `6000.5.9f1`  
> **Scenes:** `MainMenu` -> `SelectNation` -> `Map01` (ตั้งค่าใน Build Settings ตามลำดับแล้ว)  
> **Backup Branch:** `midterm-draft-backup` (เก็บร่าง Midterm เดิมไว้แยกต่างหาก)

---

## 1. Custom Assets ที่นำเข้าครบทั้ง 6 หมวด (Assets Part: 12/12)

1. **ระบบพื้นที่ (Terrain & Forest) บน Hex** (`Assets/Textures/Custom_Assignments/Terrain/`, `Forest/`)
   - พื้นที่ Hex ครบ **11 แบบ**: `ocean`, `grassland`, `prairie`, `savannah`, `plain`, `tundra`, `desert`, `swamp`, `arctic`, `hills`, `mountains`
   - ป่า Hex ครบ **7 แบบ**: `conifer_forest`, `broadleaf_forest`, `savanna_woodland`, `mixed_forest`, `boreal_forest`, `scrub_forest`, `rainforest`
2. **ระบบยูนิต (Units)** (`Assets/Textures/Custom_Assignments/LandUnits/`, `NavalUnits/`)
   - ยูนิตทางบกครบ **24 อาชีพ** (256x256 RGBA): `Free Colonists`, `Veteran Soldiers`, `Hardy Pioneers`, `Plain Indians`, `Tropical Indians`, `Seasoned Scouts`, `Farmers`, `Fishermen`, `Lumberjacks`, `Carpenters`, `Ore Miners`, `Blacksmiths`, `Sugar Planters`, `Tobacco Planters`, `Cotton Planters`, `Fur Trappers`, `Rum Distillers`, `Tobacconists`, `Cotton Weavers`, `Fur Traders`, `Gunsmiths`, `Missionaries`, `Statesmen`, `Petty Criminals`
   - ยูนิตเรือครบ **6 ลำ**: `Caravel`, `Merchantman`, `Galleon`, `Privateer`, `Frigate`, `Man-o-War`
3. **ระบบสินค้า (Products)** (`Assets/Textures/Custom_Assignments/Resources/`)
   - สินค้าครบ **16 ชนิด** + ไอคอนอาหารทะเล (`fish.png`) และค้อนก่อสร้าง (`hammer.png`): `Food (Corn / Fish)`, `Sugar`, `Tobacco`, `Cotton`, `Furs`, `Lumber`, `Iron Ore`, `Silver`, `Horse`, `Rum`, `Cigar`, `Cloth`, `Coat`, `Trade Goods`, `Tools`, `Musket`
4. **Background & UI Faction** (`Leaders/`, `Flags/`, `UI/MainMenu/`, `UI/SelectNation/`)
   - รูปผู้นำครบ **13 ชาติ** (5 ชาติยุโรป: `England`, `France`, `Spain`, `Netherland`, `Portugal` + 8 เผ่าพื้นเมือง: `Sioux`, `Tupi`, `Iroquois`, `Apache`, `Aztec`, `Huron`, `Maya`, `Inca`) พร้อมธงประจำชาติครบทุกฝ่าย
   - พื้นหลังหน้า `MainMenu` และหน้า `SelectNation` (1920x1080)
5. **Background & UI Panels / Dialogs** (`UI/TownPanel/`, `UI/EuropeHarbor/`, `UI/Dialogs/`, `UI/SplashScreens/`)
   - พื้นหลังหน้า `TownPanel`, `EuropePanel`, กล่อง Dialog (`King`, `Native`, `Colony`), ปุ่ม HUD และ **7 Event Splash Screens**
6. **Building ทั้ง 16 ใน TownPanel** (`Buildings/`, `Assets/Scripts/BuildingSO/`)
   - ไอคอนสิ่งปลูกสร้างครบ **16 แบบ** จัดเรียงบนตาราง 4x4 ใน `TownPanel` พร้อมกรอบ Hex สีทอง (`hex_gold_border.png`) ล็อกตำแหน่งบน 7-Hex Compass

---

## 2. ระบบที่พัฒนาเพิ่ม (Production Features: 3/3)

### A. ระบบ 16 อาคารและการก่อสร้างในเมือง (`BuildingData`, `BuildingSlot`, `Town`)
- **Starter Buildings 8 หลัง** (พร้อมใช้งานทันทีเมื่อตั้งเมือง): `Town Hall`, `Carpenter's Shop`, `Warehouse`, `Blacksmith's House`, `Rum Distiller's House`, `Tobacconist's House`, `Weaver's House`, `Fur Trader's House`
- **Constructible Blueprints 8 หลัง** (คลิกเลือกคิวก่อสร้างได้): `Stockade`, `Church`, `Schoolhouse`, `Armory`, `Printing Press`, `Stable`, `Custom House`, `Dock`
- **Construction & Rush Build:** ลากคนเข้า `Carpenter's Shop` เพื่อแปลง `Lumber -> Hammers` สร้างอาคารต่อเทิร์น หรือกดปุ่ม **Rush (Gold)** เพื่อสร้างเสร็จทันที

### B. ระบบแปรรูปสินค้า + อาชีพผู้เชี่ยวชาญ x2 (Expert Multiplier)
- แปรรูปวัตถุดิบอัตโนมัติทุกเทิร์นใน 6 โรงงาน + ช่างไม้:
  - `Iron Ore -> Tools` (Expert: `Blacksmith`)
  - `Sugar -> Rum` (Expert: `Rum Distiller`)
  - `Tobacco -> Cigars` (Expert: `Tobacconist`)
  - `Cotton -> Cloth` (Expert: `Cotton Weaver`)
  - `Furs -> Coats` (Expert: `Fur Trader`)
  - `Tools -> Muskets` (Expert: `Gunsmith`)
  - `Lumber -> Hammers` (Expert: `Carpenter`)
  - `Town Hall` เพิ่ม Bells (Expert: `Statesman`) / `Church` เพิ่ม Crosses (Expert: `Missionary`)
- หากใส่ **Expert ตรงสาย** ผลผลิตเพิ่มเป็น **x2** (และแสดงสถานะ `(x2)` สีทองบน Building Slot)

### C. ความสามารถพิเศษของอาคาร & การเติบโตของอาณานิคม
- **Colony Food Growth:** สะสมอาหารครบ **100 Food** จะเกิด **Free Colonist** ใหม่ในเมืองอัตโนมัติ
- **Church Crosses & Immigration:** สะสมครบ **20 Crosses** ส่งผู้อพยพจากยุโรปมารอที่ท่าเรือยุโรปทันที
- **Warehouse:** เพิ่มเพดานเก็บสินค้าแต่ละชนิดเป็น **300**
- **Dock:** เพิ่มโบนัสอาหาร **+2 Food** บนช่อง `Ocean` รอบเมือง
- **Stable:** ขยายพันธุ์ม้า **+2 Horses/เทิร์น** เมื่อเมืองมีม้า `>= 2` และอาหาร `>= 10`
- **Stockade:** เพิ่มพลังป้องกันเมือง **+2 Defense Strength**
- **Printing Press:** เพิ่มผลผลิต Liberty Bells ของ `Town Hall` **+50%**
- **Schoolhouse:** ลาก `Free Colonist` หรือ `Petty Criminal` เข้าไปฝึกเป็น **Expert เฉพาะทาง** ใน **3 เทิร์น**
- **Custom House:** ขายสินค้าแปรรูปที่มีเกิน **20 หน่วย** ส่งออกยุโรปอัตโนมัติทุกเทิร์น

### D. ระบบท่าเรือยุโรป (Europe Harbor), Map HUD และ Event ต่างๆ
- **Europe Harbor:** ปุ่ม **Recruit (400G)** จ้างผู้อพยพมาที่ท่าเรือ, **Purchase Ship** ซื้อเรือ 6 แบบ, **Train Specialist** ฝึกยูนิตเฉพาะทางครบทั้ง 22 สาย
- **Map HUD & King's Quest:** แถบ HUD ด้านบนแสดงธงชาติ, ชื่อชาติ, ปี, เทิร์น, Gold และเป้าหมาย **King's Quest** (ส่งออก `Sugar >= 10`, `Tobacco >= 10`, `Cotton >= 10` รับรางวัล **+500G**)
- **7 Event Splash Screens:** `First Colony Founded`, `First Trade Completed`, `First Native Contact`, `War Declaration`, `King's Quest Completed`, `Victory`, `Defeat`

---

## 3. วิธีเล่น & ปุ่มลัด (Controls / 5-Minute Gameplay Checklist)

- **เมาส์ซ้ายบนแผนที่ / เมือง:** เลือกยูนิต, เข้า `TownPanel`, เลือกคิวสร้าง Building, ลาก/วางคนงานลงช่อง Hex หรือช่อง Building, ลากสินค้าขึ้น/ลงเรือใน Port & Europe Harbor
- **เมาส์ขวาบนแผนที่:** เดินยูนิตไปยัง Hex ข้างเคียง / โจมตี / ขึ้นเรือ / ลงเรือ / ก่อตั้งเมือง
- **ปุ่มลัดด้านล่างแผนที่ (`MapHUDController`):**
  - `Tab` — สลับเลือกยูนิตถัดไป (`Next Unit`)
  - `P` — ถางป่า (`Clear Forest` สำหรับ Pioneer)
  - `B` — สร้างเมือง (`Build Town` เมื่ออยู่บนพื้นดินที่สร้างได้)
  - `Enter` — เปิดหน้าต่างเมืองที่ยืนอยู่ (`Open Town`)
  - `E` — เปิดหน้าต่างท่าเรือยุโรป (`Europe Harbor`)
  - `Backspace` — จบเทิร์น (`End Turn`)
