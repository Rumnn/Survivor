# 🎮 Horde Survivor - Quick Reference Guide

## 📋 Danh Sách Script Tạo Ra

| Script | Mục Đích | Gắn Vào |
|--------|---------|---------|
| `GameManager.cs` | Quản lý trạng thái game, XP, nâng cấp, độ khó | Gameobject "GameManager" |
| `KnightController.cs` | Di chuyển, tấn công, HP Kị sĩ | Gameobject "Knight" |
| `EnemyController.cs` | Di chuyển kẻ địch, nhận damage, rơi XP | Prefab "Enemy" |
| `Projectile.cs` | Xử lý đạn, gây sát thương | Prefab "Projectile" |
| `XPOrb.cs` | XP rơi từ kẻ địch, hút tự động | Prefab "XPOrb" |
| `EnemySpawner.cs` | Spawn kẻ địch quanh Knight | Gameobject "EnemySpawner" |
| `UIManager.cs` | Quản lý UI (HP, XP bar, Level, Score, Menu) | Gameobject "UIManager" |
| `CameraFollower.cs` | Camera theo dõi Knight | Main Camera |

---

## 🚀 Quick Setup Steps (Tóm tắt 5 phút)

### Step 1: Tạo Gameobject Knight
```
Knight (Square Sprite)
├── Components:
│   ├── SpriteRenderer (sprite: knight.png)
│   ├── Rigidbody2D (Dynamic, Gravity = 0)
│   ├── BoxCollider2D (NOT Trigger)
│   └── KnightController script
├── Tag: "Player"
└── Child: ShootPoint (Position: 0.5, 0, 0)
```

### Step 2: Tạo Prefab Enemy
```
Enemy (Circle Sprite)
├── Components:
│   ├── SpriteRenderer (sprite: slime.png)
│   ├── Rigidbody2D (Dynamic)
│   ├── CircleCollider2D (NOT Trigger)
│   └── EnemyController script
└── Drag vào Assets/Prefabs/Enemy.prefab
```

### Step 3: Tạo Prefab Projectile
```
Projectile (Triangle Sprite)
├── Components:
│   ├── SpriteRenderer
│   ├── Rigidbody2D (Dynamic)
│   ├── BoxCollider2D (IS Trigger)
│   └── Projectile script
└── Drag vào Assets/Prefabs/Projectile.prefab
```

### Step 4: Tạo Prefab XPOrb
```
XPOrb (Circle Sprite, nhỏ)
├── Components:
│   ├── SpriteRenderer
│   ├── Rigidbody2D (Dynamic)
│   ├── CircleCollider2D (IS Trigger)
│   └── XPOrb script
└── Drag vào Assets/Prefabs/XPOrb.prefab
```

### Step 5: Tạo Singleton GameManager & EnemySpawner
```
GameManager (Empty)
├── GameManager script
└── References:
    ├── UIManager
    ├── EnemySpawner
    └── Knight

EnemySpawner (Empty)
└── EnemySpawner script
    └── Enemy Prefab
```

### Step 6: Tạo UI với Canvas
```
Canvas
├── Panel: MainCanvas (để background)
├── HealthPanel (HP + XPBar ở góc trên trái)
├── LevelText (Góc trên phải)
├── ScoreText (Giữa màn hình)
├── EnemyCountText
├── UpgradeMenuPanel (Ẩn đi)
└── GameOverPanel (Ẩn đi)
```

### Step 7: Assign UI vào UIManager
```
UIManager script
├── healthBar → Image fill của HealthBar
├── xpBar → Image fill của XPBar
├── levelText, scoreText, etc. → Text elements
├── upgradeMenuPanel, upgradeButtons[3], upgradeDescriptions[3]
└── gameOverPanel, gameOverTimeText, restartButton
```

### Step 8: Setup Camera
```
Main Camera
├── Position: (0, 0, -10)
├── Size: 5
└── CameraFollower script
    └── Target: Knight
```

---

## 🎮 Các Phím Điều Khiển

| Phím | Hành Động |
|------|----------|
| **W / ↑** | Di chuyển lên |
| **A / ←** | Di chuyển trái |
| **S / ↓** | Di chuyển xuống |
| **D / →** | Di chuyển phải |
| **Chuột trái** | Chọn nâng cấp (khi menu xuất hiện) |

---

## 📊 Giá Trị Mặc Định

### Knight
- Speed: 5 m/s
- HP: 100
- Fire Rate: 1.5s (bắn mỗi 1.5 giây)
- Detection Range: 15

### Enemy (Slime)
- Speed: 2 m/s
- HP: 1 (chỉ 1 hit chết)
- Damage to Player: 10
- Attack Cooldown: 1s
- XP Reward: 10

### Projectile
- Speed: 15 m/s
- Damage: 15
- Lifetime: 5s

### Game
- XP to Level Up: 100
- Difficulty Scale: Cứ 60s tăng tốc độ kẻ địch & spawn +20%
- Max Enemies: 100 (tuỳ máy)

---

## 🔧 Customize Game (Những Thay Đổi Phổ Biến)

### Tăng Độ Khó Nhanh Hơn
```csharp
// Trong GameManager.Start()
difficultyScaleTime = 30f;  // Thay từ 60 sang 30 giây
difficultyIncreasePercentage = 0.3f;  // Thay từ 20% sang 30%
```

### Tăng Số Lượng Kẻ Địch
```csharp
// EnemySpawner
baseSpawnCount = 3;  // Thay từ 1 sang 3
baseSpawnInterval = 1f;  // Thay từ 2 sang 1 giây
```

### Tăng Sới Sát Thương Kị Sĩ
```csharp
// KnightController
baseFireRate = 0.8f;  // Bắn nhanh hơn (từ 1.5)
// Projectile
baseDamage = 25;  // Sát thương cao hơn (từ 15)
```

### Tăng HP Kị Sĩ
```csharp
// KnightController
maxHealth = 150;  // Từ 100 sang 150
```

---

## 🐛 Debugging Tips

### Knight Không Di Chuyển?
- Kiểm tra Rigidbody2D Body Type = **Dynamic**
- Kiểm tra Input Settings có WASD không

### Không Có Đạn?
- Kiểm tra Projectile Prefab assign vào KnightController
- Kiểm tra ShootPoint child gameobject tồn tại
- Kiểm tra kẻ địch có trong Detection Range không

### Không Spawn Kẻ Địch?
- Kiểm tra Enemy Prefab assign trong EnemySpawner
- Kiểm tra Knight gameobject đang active
- Nhìn vào Console xem có error không

### UI Không Hiển Thị?
- Kiểm tra Canvas Layer (nhấn chọn Canvas, kiểm tra Sort Order)
- Kiểm tra Text components có placeholder text không
- Kiểm tra UIManager script đã assign đúng vào GameManager chưa

---

## 💡 Game Design Tips

### Balancing Enemy Difficulty
- Nếu quá dễ: Tăng `difficultyScaleTime` xuống 30s, hoặc tăng `baseSpawnCount`
- Nếu quá khó: Tăng `maxHealth` của Knight, giảm `damageToPlayer` của Enemy

### Upgrade Values
- Hiện tại nâng cấp tăng: Speed +20%, Damage +30%, FireRate +15%
- Có thể tuỳ chỉnh trong `GameManager.ApplyUpgrade()`

### Progression Curve
- Level 1-3: Dễ dàng làm quen
- Level 4-7: Bắt đầu khó, cần nâng cấp smart
- Level 8+: Hỗn loạn, quán tính tấn công

---

## 📚 Tài Liệu Thêm

- **SETUP_GUIDE.md**: Hướng dẫn chi tiết từng bước setup
- **Script Documentation**: Mỗi script có comment giải thích
- **Unity Docs**: https://docs.unity3d.com/

---

## 🎉 Sau Khi Setup Xong

1. **Nhấn Play** và kiểm tra game chơi được không
2. **Thử nâng cấp** xem có hoạt động không
3. **Để mắt đến FPS** - nếu lag, giảm số kẻ địch
4. **Custom Sprites** - thay Square/Circle thành sprite thực
5. **Add Sound/Music** - tùy ý (không bắt buộc)
6. **Build & Deploy** - khi sẵn sàng

---

**Good luck! Happy coding! 🚀**
