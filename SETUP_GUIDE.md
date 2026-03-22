# 🎮 Horde Survivor - Unity Setup Guide

## Mục Lục
1. [Tổng Quan](#tổng-quan)
2. [Chuẩn Bị Tài Nguyên](#chuẩn-bị-tài-nguyên)
3. [Setup Các Gameobject](#setup-các-gameobject)
4. [Tạo Prefab](#tạo-prefab)
5. [Setup UI](#setup-ui)
6. [Camera Và Scene Setup](#camera-và-scene-setup)
7. [Test Game](#test-game)

---

## Tổng Quan

**Horde Survivor** là một game 2D Vampire Survivors-style với:
- Nhân vật chính: **Kị sĩ (Knight)** tự động tấn công
- Kẻ địch: **Horde** spawn liên tục
- Hệ thống: **XP, Level-Up, Upgrade**
- UI: **HP Bar, XP Bar, Level, Score, Upgrade Menu, Game Over Screen**

---

## Chuẩn Bị Tài Nguyên

### 1. **Sprite Cần Có** (tạo hoặc download từ asset store)

**Trong Assets/Sprites/** (tạo folder này nếu chưa có):

```
Assets/
├── Sprites/
│   ├── knight.png          # Sprite Kị sĩ (64x64 hoặc 128x128)
│   ├── slime.png           # Sprite kẻ địch (64x64)
│   ├── sword_slash.png     # Sprite đạn/kiếm (32x32)
│   └── xp_orb.png          # Sprite XP (16x16)
└── Scripts/
    ├── GameManager.cs
    ├── KnightController.cs
    ├── EnemyController.cs
    ├── Projectile.cs
    ├── XPOrb.cs
    ├── EnemySpawner.cs
    └── UIManager.cs
```

**Lưu ý:** 
- Nếu chưa có sprite, bạn có thể tạm dùng Unity Primitive (hình vuông/tròn) để test, sau đó thay sprite.
- Import các sprite với settings: **Texture Type = Sprite (2D and UI)**, **Pixels Per Unit = 100**

---

## Setup Các Gameobject

### 2. **Tạo Gameobject "Knight" (Tầng: Default)**

1. Trong Hierarchy, **Right Click > 2D Object > Sprites > Square** → đặt tên "Knight"
2. **Position:** (0, 0, 0)
3. **Scale:** (1, 1, 1)
4. **Thêm Components:**
   - **SpriteRenderer:** Assign sprite `knight.png` (hoặc để Square)
   - **Rigidbody 2D:**
     - Body Type: Dynamic
     - Gravity Scale: 0
     - Constraints: Freeze Rotation Z
   - **BoxCollider 2D:** 
     - Is Trigger: ❌ (Unchecked)
     - Size: (1, 1)
   - **Script: KnightController**
     - Base Speed: 5
     - Max Health: 100
     - Detection Range: 15
     - Tag: Gắn tag "Player" (tạo tag nếu chưa có)

5. **Thêm Child Gameobject "ShootPoint":**
   - **Position:** (0.5, 0, 0) - ở phía trước Kị sĩ
   - Không cần component nào

---

### 3. **Tạo Gameobject "Enemy" (Sẽ thành Prefab)**

1. **Right Click > 2D Object > Sprites > Circle** → đặt tên "Enemy"
2. **Position:** (5, 5, 0)
3. **Scale:** (0.8, 0.8, 1)
4. **Thêm Components:**
   - **SpriteRenderer:** Assign sprite `slime.png` (hoặc để Circle, đổi color thành xanh)
   - **Rigidbody 2D:**
     - Body Type: Dynamic
     - Gravity Scale: 0
     - Constraints: Freeze Rotation Z
   - **CircleCollider 2D:**
     - Is Trigger: ❌ (Unchecked)
     - Radius: 0.4
   - **Script: EnemyController**
     - Base Speed: 2
     - Max Health: 1
     - Damage To Player: 10
     - Attack Cooldown: 1
     - XP Reward: 10

---

### 4. **Tạo Gameobject "Projectile" (Sẽ thành Prefab)**

1. **Right Click > 2D Object > Sprites > Triangle** → đặt tên "Projectile"
2. **Position:** (0, 0, 0)
3. **Scale:** (0.3, 0.3, 1)
4. **Thêm Components:**
   - **SpriteRenderer:** Assign sprite `sword_slash.png` (hoặc để Triangle, đổi color thành vàng)
   - **Rigidbody 2D:**
     - Body Type: Dynamic
     - Gravity Scale: 0
     - Constraints: Freeze Rotation Z
   - **BoxCollider 2D:**
     - Is Trigger: ✅ (Checked)
     - Size: (0.3, 0.3)
   - **Script: Projectile**
     - Base Speed: 15
     - Base Damage: 15
     - Max Lifetime: 5

---

### 5. **Tạo Gameobject "XPOrb" (Sẽ thành Prefab)**

1. **Right Click > 2D Object > Sprites > Circle** → đặt tên "XPOrb"
2. **Position:** (0, 0, 0)
3. **Scale:** (0.4, 0.4, 1)
4. **Thêm Components:**
   - **SpriteRenderer:** Assign sprite `xp_orb.png` (hoặc để Circle, đổi color thành muỡi)
   - **Rigidbody 2D:**
     - Body Type: Dynamic
     - Gravity Scale: 0
     - Constraints: Freeze Rotation Z
   - **CircleCollider 2D:**
     - Is Trigger: ✅ (Checked)
     - Radius: 0.2
   - **Script: XPOrb**
     - XP Value: 10
     - Attraction Range: 3
     - Attraction Speed: 8

---

### 6. **Tạo Gameobject "EnemySpawner" (Không hiển thị)**

1. **Right Click > Create Empty** → đặt tên "EnemySpawner"
2. **Position:** (0, 0, 0)
3. **Thêm Components:**
   - **Script: EnemySpawner**
     - Base Spawn Count: 1
     - Base Spawn Interval: 2
     - Spawn Distance: 15
     - Spawn Radius Variation: 3
     - Max Enemies On Screen: 100

---

### 7. **Tạo Gameobject "GameManager" (Không hiển thị)**

1. **Right Click > Create Empty** → đặt tên "GameManager"
2. **Position:** (0, 0, 0)
3. **Thêm Components:**
   - **Script: GameManager**
     - Difficulty Scale Time: 60
     - References (sẽ assign sau khi tạo UI)

---

## Tạo Prefab

### 8. **Tạo 3 Prefab từ Gameobject**

1. **Enemy Prefab:**
   - Kéo gameobject "Enemy" từ Hierarchy vào **Assets/Prefabs/** (tạo folder này)
   - Xuất hiện "Enemy.prefab"
   - Xóa Enemy gameobject từ Hierarchy

2. **Projectile Prefab:**
   - Kéo gameobject "Projectile" từ Hierarchy vào **Assets/Prefabs/**
   - Xuất hiện "Projectile.prefab"
   - Xóa Projectile gameobject từ Hierarchy

3. **XPOrb Prefab:**
   - Kéo gameobject "XPOrb" từ Hierarchy vào **Assets/Prefabs/**
   - Xuất hiện "XPOrb.prefab"
   - Xóa XPOrb gameobject từ Hierarchy

### 9. **Assign Prefab vào Scripts**

1. **Chọn Knight gameobject:**
   - Trong Inspector, tìm **KnightController**
   - **Projectile Prefab:** Kéo "Projectile.prefab" vào field
   - **Shoot Point:** Kéo "ShootPoint" child gameobject vào field

2. **Chọn EnemySpawner gameobject:**
   - Trong Inspector, tìm **EnemySpawner**
   - **Enemy Prefab:** Kéo "Enemy.prefab" vào field

3. **Chọn Enemy Prefab file:**
   - Mở file "Enemy.prefab" để edit
   - Trong EnemyController script:
     - **XP Orb Prefab:** Kéo "XPOrb.prefab" vào field
   - Save prefab

---

## Setup UI

### 10. **Tạo Canvas & UI Elements**

1. **Tạo Canvas:**
   - **Right Click in Hierarchy > UI > Legacy > Panel** → sẽ tự tạo Canvas
   - **Rename:** "MainCanvas"

2. **Tạo UI Layout (Sắp xếp các phần tử):**
   - Chọn Canvas, trong Inspector > Canvas tuỳ chỉnh nếu cần
   
3. **Thêm các UI Elements vào Canvas:**

#### **A) Health Bar Panel (Góc trên trái)**
- **Create > Panel** → đặt tên "HealthPanel"
  - Position: (-300, 300, 0) hoặc tuỳ ý
  - Size: (200, 30)
  - Image: Tắt (hoặc để background nhạt)

  - **Child > Image** → đặt tên "HealthBarFill"
    - Anchor: Left
    - Size: (200, 30)
    - Image Color: Xanh lá (Green)
    - Image Type: Filled (Horizontal)
  
  - **Child > Text** → đặt tên "HealthText"
    - Text: "HP: 100/100"
    - Font Size: 20
    - Alignment: Center

#### **B) XP Bar Panel (Góc trên trái, dưới HP)**
- **Create > Panel** → đặt tên "XPPanel"
  - Position: (-300, 250, 0)
  - Size: (200, 20)

  - **Child > Image** → đặt tên "XPBarFill"
    - Size: (200, 20)
    - Image Color: Vàng (Yellow)
    - Image Type: Filled (Horizontal)
  
  - **Child > Text** → đặt tên "XPText"
    - Text: "XP: 0/100"
    - Font Size: 14

#### **C) Level Text (Góc trên phải)**
- **Create > Text** → đặt tên "LevelText"
  - Position: (300, 300, 0)
  - Text: "Level: 1"
  - Font Size: 32
  - Alignment: Top Right

#### **D) Score/Time Text (Góc trên giữa)**
- **Create > Text** → đặt tên "ScoreText"
  - Position: (0, 300, 0)
  - Text: "Time: 00:00"
  - Font Size: 24
  - Alignment: Top Center

#### **E) Enemy Count Text (Góc trên phải, dưới Level)**
- **Create > Text** → đặt tên "EnemyCountText"
  - Position: (300, 250, 0)
  - Text: "Enemies: 0"
  - Font Size: 16
  - Alignment: Top Right

#### **F) Upgrade Menu Panel (Che toàn màn hình)**
- **Create > Panel** → đặt tên "UpgradeMenuPanel"
  - Anchor: Stretch All
  - Size: (0, 0)
  - Image Color: Đen 50% transparency (0, 0, 0, 0.5)
  - Initially Off: ✅ (Tắt khi start)

  - **Child > Panel** → đặt tên "UpgradeBox"
    - Size: (400, 300)
    - Position: (0, 0, 0)
    - Anchor: Center
    - Image Color: Xám
    
    - **Child > Text** → "Title"
      - Text: "Choose an Upgrade!"
      - Font Size: 28
      - Position: (0, 120, 0)
    
    - **Child > Button** → "UpgradeButton1" (3 lần cho 3 nút)
      - Position: (-150, 40, 0)
      - Size: (100, 60)
      - Text: thay đổi theo nhu cầu
    
    - **Child > Button** → "UpgradeButton2"
      - Position: (0, 40, 0)
    
    - **Child > Button** → "UpgradeButton3"
      - Position: (150, 40, 0)

#### **G) Game Over Screen (Che toàn màn hình)**
- **Create > Panel** → đặt tên "GameOverPanel"
  - Anchor: Stretch All
  - Size: (0, 0)
  - Image Color: Đen 70% transparency
  - Initially Off: ✅

  - **Child > Panel** → "GameOverBox"
    - Size: (400, 300)
    - Anchor: Center
    - Position: (0, 0, 0)
    - Image Color: Xám đậm
    
    - **Child > Text** → "GameOverText"
      - Text: "GAME OVER"
      - Font Size: 40
      - Position: (0, 100, 0)
    
    - **Child > Text** → "TimeText"
      - Text: "Survival Time: 01:30"
      - Font Size: 20
      - Position: (0, 40, 0)
    
    - **Child > Text** → "LevelText"
      - Text: "Level Reached: 5"
      - Font Size: 20
      - Position: (0, 0, 0)
    
    - **Child > Button** → "RestartButton"
      - Text: "Restart"
      - Size: (150, 50)
      - Position: (0, -60, 0)

---

### 11. **Assign UI Elements vào UIManager**

1. **Tạo Gameobject UIManager:**
   - **Right Click > Create Empty** → đặt tên "UIManager"
   - Thêm Component: **Script: UIManager**

2. **Assign các UI Elements (trong Inspector của UIManager):**
   - **Health Bar:** Kéo "HealthBarFill" Image vào
   - **Health Text:** Kéo "HealthText" vào
   - **XP Bar:** Kéo "XPBarFill" Image vào
   - **XP Text:** Kéo "XPText" vào
   - **Level Text:** Kéo "LevelText" vào
   - **Score Text:** Kéo "ScoreText" vào
   - **Enemy Count Text:** Kéo "EnemyCountText" vào

3. **Upgrade Menu:**
   - **Upgrade Menu Panel:** Kéo "UpgradeMenuPanel" vào
   - **Upgrade Buttons [0-2]:** Kéo 3 Button vào mảng
   - **Upgrade Descriptions [0-2]:** Tạo Text child trong mỗi button, kéo vào mảng

4. **Game Over Screen:**
   - **Game Over Panel:** Kéo "GameOverPanel" vào
   - **Game Over Time Text:** Kéo "TimeText" vào
   - **Game Over Level Text:** Kéo "LevelText" vào
   - **Restart Button:** Kéo "RestartButton" vào

---

### 12. **Assign UIManager vào GameManager**

1. **Chọn GameManager gameobject**
2. Trên **GameManager script** component:
   - **UI Manager:** Kéo "UIManager" gameobject vào
   - **Enemy Spawner:** Kéo "EnemySpawner" gameobject vào
   - **Knight:** Kéo "Knight" gameobject vào

---

## Camera Và Scene Setup

### 13. **Setup Camera**

1. **Chọn Main Camera trong Hierarchy**
2. **Inspector settings:**
   - **Position:** (0, 0, -10)
   - **Size:** 5 (hoặc tuỳ chiều rộng scene)
   - **Clear Flags:** Solid Color
   - **Background:** Đen hoặc màu tối

3. **Thêm Script theo dõi Knight:**
   - Thêm Component: **New Script** → "CameraFollower.cs"

```csharp
using UnityEngine;

public class CameraFollower : MonoBehaviour
{
    public Transform target;
    public float smoothSpeed = 5f;

    private void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 desiredPosition = new Vector3(target.position.x, target.position.y, -10f);
        transform.position = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed * Time.deltaTime);
    }
}
```

   - **Target:** Kéo "Knight" vào field

---

### 14. **Setup Tags & Layers**

1. **Tạo Tag "Player":**
   - **In Project Settings > Tags and Layers**
   - Thêm Tag: "Player"
   - Gắn tag "Player" cho Knight gameobject

2. **Optional - Tạo Layer "Enemy":**
   - Tạo Layer "Enemy"
   - Gắn layer này cho Enemy Prefab

---

## Test Game

### 15. **Test Setup**

1. **Press Play** ▶️
2. **Kiểm tra:**
   - ✅ Knight di chuyển được (WASD / Arrow Keys)
   - ✅ Kẻ địch spawn quanh Knight
   - ✅ Knight tự động bắn kẻ địch gần nhất
   - ✅ Kẻ địch di chuyển về phía Knight
   - ✅ Khi kẻ địch chạm Knight, Knight mất máu
   - ✅ Khi kẻ địch bị tiêu diệt, XP Orb rơi
   - ✅ XP Orb tự động hút về Knight khi gần
   - ✅ HP Bar & XP Bar cập nhật
   - ✅ Level, Score, Enemy Count cập nhật
   - ✅ Khi XP đầy, menu nâng cấp xuất hiện
   - ✅ Chọn nâng cấp, game tiếp tục
   - ✅ Khi HP = 0, Game Over screen xuất hiện

---

## Ghi Chú Quan Trọng

### **Nếu Frame Rate Thấp:**
- Giảm **Max Enemies On Screen** trong EnemySpawner
- Giảm **Base Spawn Count** hoặc **Base Spawn Interval**

### **Nếu Muốn Tăng/Giảm Độ Khó:**
- **GameManager:**
  - `difficultyScaleTime`: Thay đổi từ 60 thành 30 để tăng độ khó nhanh hơn
  - `difficultyIncreasePercentage`: Thay từ 0.2 (20%) thành 0.3 (30%)

### **Nếu Muốn Custom Upgrade Values:**
- Mở **UIManager.cs** → sửa `UpdateUpgradeDescriptions()` và con số boost trong **GameManager.cs**

---

## Lỗi Thường Gặp & Cách Khắc Phục

| Lỗi | Nguyên Nhân | Cách Khắc Phục |
|-----|-----------|----------------|
| Knight không di chuyển | Rigidbody 2D Body Type không phải Dynamic | Đặt Body Type = Dynamic |
| Projectile không bắn | Projectile Prefab không assign | Assign Prefab trong KnightController |
| Enemy không spawn | Enemy Prefab không assign | Assign Prefab trong EnemySpawner |
| UI không cập nhật | UIManager không assign trong GameManager | Kéo UIManager vào GameManager.uiManager |
| Knight máu không giảm | Tag "Player" chưa gắn | Gắn tag "Player" cho Knight |

---

**Chúc bạn phát triển game vui vẻ! 🎮🎉**
