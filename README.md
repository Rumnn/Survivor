# 🎮 Horde Survivor - Vampire Survivors Clone

**A 2D Top-Down Horde Survival Game made with Unity & C#**

---

## 📖 Game Overview

**Horde Survivor** là một prototype game kiểu **Vampire Survivors** đơn giản nhưng đầy đủ các tính năng cốt lõi:

- 🛡️ **Nhân vật:** Kị sĩ (Knight) tự động tấn công
- 👹 **Kẻ địch:** Đám đông Slime/Goblin spawn liên tục
- 🎯 **Cơ chế:** Thu thập XP, nâng cấp, tăng độ khó
- 📊 **UI:** HP Bar, XP Bar, Level, Score timer, Upgrade Menu
- ⏱️ **Thời gian:** Sống sót càng lâu càng cao điểm
- 🔥 **Thử Thách:** Né kẻ địch, cân bằng tấn công & phòng thủ

---

## 🚀 Quick Start (3 Bước)

### 1️⃣ **Clone/Tải Dự Án**
```bash
Dự án này đã được thiết lập trong d:/My2D/Survivor/
Mở Survivor.slnx trong Unity

Hoặc nếu chưa có project:
- Tạo project 2D mới trong Unity
- Copy Assets/Scripts sang
```

### 2️⃣ **Follow Setup Guide**
```
Mở SETUP_GUIDE.md và làm theo từng bước
Hoặc xem QUICK_REFERENCE.md để overview nhanh
```

### 3️⃣ **Press Play & Enjoy!**
```
Nhấn Play ▶️ trong Unity Editor
Điều khiển Knight bằng WASD + mũi tên
```

---

## 📁 Project Structure

```
Survivor/
├── Assets/
│   ├── Scripts/
│   │   ├── GameManager.cs           # Quản lý game state
│   │   ├── KnightController.cs      # Nhân vật chính
│   │   ├── EnemyController.cs       # Kẻ địch
│   │   ├── Projectile.cs            # Đạn
│   │   ├── XPOrb.cs                 # XP drop
│   │   ├── EnemySpawner.cs          # Spawn system
│   │   ├── UIManager.cs             # UI controller
│   │   └── CameraFollower.cs        # Camera跟踪
│   ├── Prefabs/
│   │   ├── Enemy.prefab
│   │   ├── Projectile.prefab
│   │   └── XPOrb.prefab
│   ├── Sprites/
│   │   ├── knight.png
│   │   ├── slime.png
│   │   ├── sword_slash.png
│   │   └── xp_orb.png
│   └── Scenes/
│       └── SampleScene.unity        # Main scene
├── SETUP_GUIDE.md                   # Chi tiết step-by-step
├── QUICK_REFERENCE.md               # Cheat sheet
└── README.md                        # File này
```

---

## 🎮 How to Play

### Controls
| Phím | Hành động |
|------|----------|
| **WASD** / **Arrow Keys** | Di chuyển |
| **Mouse Click** | Chọn nâng cấp |

### Mechanics
1. **Dodge Enemies** 🏃 - Tránh va chạm, mất HP mỗi lần chạm
2. **Auto-Attack** 🗡️ - Bắn enemy gần nhất tự động
3. **Collect XP** ✨ - Enemy rơi XP khi chết
4. **Level Up** 📈 - Chọn 1 trong 3 nâng cấp
5. **Survive Long** ⏰ - Sống sót lâu nhất = score cao nhất

### Upgrades Available
- 💨 **Movement Speed** - Di chuyển nhanh hơn
- ⚔️ **Projectile Damage** - Đạn mạnh hơn
- 🔄 **Fire Rate** - Bắn nhanh hơn

---

## 🛠️ Installation & Setup

### Requirements
- **Unity 2022 LTS+** (hoặc 2020.3+)
- **Textmesh Pro** (có sẵn trong Unity)
- **Input System** (hoặc dùng Legacy Input)

### Step-by-Step Setup

#### Option A: Dùng Project Hiện Có
```
1. Mở Survivor folder trong Unity
2. SceneManager sẽ tự load SampleScene
3. Xem SETUP_GUIDE.md để kiểm tra setup
4. Nhấn Play! 🎮
```

#### Option B: Từ Đầu
```
1. Tạo project 2D mới
2. Copy Assets/Scripts vào project của bạn
3. Follow SETUP_GUIDE.md chi tiết
4. Setup Scene + Gameobject + UI
5. Play!
```

### Dùng TextMesh Pro (nếu cần)
Khi tạo UI Text lần đầu, Unity sẽ hỏi:
- Chọn "Import TextMesh Pro Essentials"
- Hoặc "Skip"

---

## 📚 Script Documentation

### GameManager.cs
**Chức năng:** Quản lý trạng thái chung game
```csharp
- Survival Time tracking
- XP & Level system
- Difficulty scaling (mỗi 60s tăng 20%)
- Upgrade system
- Game Over logic
```

**Key Methods:**
- `AddXP(int amount)` - Thêm XP
- `LevelUp()` - Xử lý lên cấp
- `ApplyUpgrade(int upgradeIndex)` - Áp dụng nâng cấp
- `GameOver()` - Kết thúc game

---

### KnightController.cs
**Chức năng:** Điều khiển Kị sĩ
```csharp
- Xử lý input (WASD)
- Di chuyển với physics
- Tấn công tự động
- Hệ thống máu
```

**Key Methods:**
- `HandleInput()` - Đọc input
- `MoveKnight()` - Di chuyển
- `HandleAttack()` - Tấn công
- `FindNearestEnemy()` - Tìm target
- `TakeDamage(int damage)` - Nhận sát thương

---

### EnemyController.cs
**Chức năng:** Logic của kẻ địch
```csharp
- Di chuyển về phía Knight
- Attack cooldown
- HP system
- Drop XP khi chết
```

**Key Methods:**
- `MoveTowardKnight()` - Đuổi
- `TakeDamage(int damage)` - Bị tấn công
- `Die()` - Khi chết
- `DropXPOrb()` - Rơi XP

---

### Projectile.cs
**Chức năng:** Đạn / kiếm khí
```csharp
- Di chuyển theo hướng
- Va chạm với kẻ địch
- Gây sát thương
```

**Key Methods:**
- `Initialize(Vector2 direction, float dmgMultiplier)` - Setup
- `OnTriggerEnter2D()` - Xử lý va chạm

---

### XPOrb.cs
**Chức năng:** Viên XP rơi xuống
```csharp
- Rơi từ kẻ địch
- Hút tự động khi gần Knight
- Thêm XP khi chạm
```

**Key Features:**
- Hút tự động trong 3m
- Physics mềm

---

### EnemySpawner.cs
**Chức năng:** Quản lý spawn
```csharp
- Spawn kẻ địch quanh Knight
- Tăng tốc độ spawn theo difficulty
- Giới hạn số lượng
```

**Key Methods:**
- `SpawnEnemies()` - Spawn batch
- `SpawnSingleEnemy()` - Spawn 1 enemy

---

### UIManager.cs
**Chức năng:** Quản lý giao diện
```csharp
- Update HP/XP bars
- Level & Score display
- Upgrade Menu
- Game Over Screen
```

**Key Methods:**
- `UpdateUI()` - Update các text & bar
- `ShowUpgradeMenu()` - Hiển thị menu nâng cấp
- `ShowGameOverMenu()` - Hiển thị game over

---

### CameraFollower.cs
**Chức năng:** Camera theo dõi
```csharp
- Smooth follow Knight
- Adjustable smoothness
```

---

## ⚙️ Customization

### Thay Đổi Difficulty

**Trong GameManager.cs:**
```csharp
public float difficultyScaleTime = 60f;        // 60 giây/lần tăng (giảm để khó hơn)
public float difficultyIncreasePercentage = 0.2f; // 20% tăng mỗi lần
```

**Ví dụ (Khó hơn):**
```csharp
difficultyScaleTime = 30f;           // Cứ 30s tăng 1 lần
difficultyIncreasePercentage = 0.4f; // Tăng 40% mỗi lần
```

---

### Thay Đổi Enemy Stats

**Trong Enemy Prefab (EnemyController.cs):**
```csharp
public float baseSpeed = 2f;          // Tốc độ di chuyển
public int maxHealth = 1;             // HP
public int damageToPlayer = 10;       // Sát thương
public int xpReward = 10;             // XP drop
```

---

### Thay Đổi Knight Stats

**Trong Knight Prefab (KnightController.cs):**
```csharp
public float baseSpeed = 5f;          // Tốc độ di chuyển
public int maxHealth = 100;           // Max HP
public float baseFireRate = 1.5f;     // Thời gian bắn (giây)
```

---

### Thay Đổi Projectile

**Trong Projectile.prefab:**
```csharp
public int baseDamage = 15;           // Sát thương
public float baseSpeed = 15f;         // Tốc độ đạn
public float maxLifetime = 5f;        // Thời gian sống (giây)
```

---

## 🐛 Common Issues & Fixes

### Issue 1: Knight Không Di Chuyển
```
❌ Lỗi: Rigidbody2D Body Type = Static
✅ Fix: Đặt thành Dynamic
```

### Issue 2: Projectile Không Bắn
```
❌ Lỗi: Projectile Prefab không assign vào KnightController
✅ Fix: Kéo Projectile.prefab vào KnightController.projectilePrefab field
```

### Issue 3: Enemy Không Spawn
```
❌ Lỗi: Enemy Prefab không assign vào EnemySpawner
✅ Fix: Kéo Enemy.prefab vào EnemySpawner.enemyPrefab field
```

### Issue 4: UI Không Hiển Thị
```
❌ Lỗi: UIManager script không assign vào GameManager
✅ Fix: Kéo UIManager gameobject vào GameManager.uiManager field
```

### Issue 5: Game Lag
```
❌ Lỗi: Quá nhiều enemy trên screen
✅ Fix:
   - Giảm maxEnemiesOnScreen trong EnemySpawner
   - Giảm baseSpawnCount
   - Giảm baseSpawnInterval
```

---

## 📊 Performance Tips

### Tối Ưu Hóa

1. **Enemy Pooling** (Optional)
   - Thay vì Instantiate/Destroy, dùng object pooling
   - Sẽ cải thiện hiệu suất khi có nhiều enemy

2. **Reduce Draw Calls**
   - Dùng 1 color cho tất cả enemy
   - Optimize sprite atlas

3. **Physics Optimization**
   - Rip Gravity
   - Bỏ constraints không cần

---

## 🎨 Asset Recommendations

### Sprites (Free Resources)
- **Itch.io** - Free 2D sprites
- **Kenney.nl** - Miễn phí game assets
- **OpenGameArt.org** - Community assets

### Music/SFX
- **Freesound.org** - Free sounds
- **KenneyNL** - Free audio

---

## 🔗 References

- **Unity Docs:** https://docs.unity3d.com/
- **2D Game Development:** https://docs.unity3d.com/Manual/2D.html
- **Physics 2D:** https://docs.unity3d.com/Manual/Physics2DReference.html

---

## 📝 Changelog

### v1.0 (Current)
- ✅ Core gameplay mechanics
- ✅ Auto-attack system
- ✅ XP & upgrade system
- ✅ Difficulty scaling
- ✅ UI system
- ✅ Game Over screen

### Future (v1.1+)
- 🔲 Sound effects & music
- 🔲 More enemy types
- 🔲 Passive effects/Items
- 🔲 Leaderboard
- 🔲 Mobile controls
- 🔲 Procedural maps

---

## 👨‍💻 Development Notes

**Game Loop:**
1. Update player input & position
2. Spawn enemies
3. Auto-shoot nearest enemy
4. Check collisions (damage)
5. Update XP & level
6. Render UI
7. Check game over

**Architecture:**
- **Singleton Pattern:** GameManager
- **Prefabs:** Enemy, Projectile, XPOrb
- **Components:** Rigidbody2D, Collider2D, SpriteRenderer
- **UI:** Canvas + TextMeshPro

---

## 📞 Support

Nếu gặp vấn đề:
1. Xem **SETUP_GUIDE.md** - Chi tiết setup
2. Xem **QUICK_REFERENCE.md** - Cheat sheet
3. Check **Common Issues** phần trên
4. Kiểm tra Console có error không (Ctrl+Shift+C)

---

## 📄 License

Dự án này do bạn tạo ra - tự do sử dụng & sửa đổi!

---

## 🎉 Next Steps

1. ✅ Setup Game (theo guide)
2. ✅ Play & test mechanics
3. ✅ Customize stats (nếu cần)
4. ✅ Add custom sprites
5. ✅ Add sound/music
6. ✅ Build & release

**Good luck & have fun! 🚀🎮**

---

Made with ❤️ for indie game developers
