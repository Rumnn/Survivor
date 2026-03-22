# ✅ Horde Survivor - Setup Checklist

Sử dụng checklist này để đảm bảo bạn đã setup đúng tất cả thứ.

---

## 📁 Phase 1: Tạo Scripts

- [x] **GameManager.cs** ✅
- [x] **KnightController.cs** ✅
- [x] **EnemyController.cs** ✅
- [x] **Projectile.cs** ✅
- [x] **XPOrb.cs** ✅
- [x] **EnemySpawner.cs** ✅
- [x] **UIManager.cs** ✅
- [x] **CameraFollower.cs** ✅

**Status:** ✅ DONE - Tất cả script đã tạo

---

## 🎮 Phase 2: Setup Gameobject Knight

- [ ] Tạo gameobject "Knight" (Square sprite)
- [ ] Thêm **SpriteRenderer** component
- [ ] Thêm **Rigidbody2D** (Body Type: Dynamic, Gravity: 0)
- [ ] Thêm **BoxCollider2D** (NOT Trigger)
- [ ] Thêm **KnightController** script
- [ ] Gắn tag "Player" cho Knight
- [ ] Tạo child gameobject "ShootPoint" (Position: 0.5, 0, 0)

**Note:** Lên đủ 7 item mới qua bước tiếp theo

---

## 👹 Phase 3: Setup Enemy Prefab

- [ ] Tạo gameobject "Enemy" (Circle sprite)
- [ ] Thêm **SpriteRenderer** component
- [ ] Thêm **Rigidbody2D** (Body Type: Dynamic, Gravity: 0)
- [ ] Thêm **CircleCollider2D** (NOT Trigger)
- [ ] Thêm **EnemyController** script
- [ ] Kéo Enemy gameobject vào **Assets/Prefabs/Enemy.prefab**
- [ ] Xóa Enemy gameobject từ Hierarchy

**Note:** Tạo folder Assets/Prefabs nếu chưa có

---

## 🗡️ Phase 4: Setup Projectile Prefab

- [ ] Tạo gameobject "Projectile" (Triangle sprite)
- [ ] Thêm **SpriteRenderer** component
- [ ] Thêm **Rigidbody2D** (Body Type: Dynamic, Gravity: 0)
- [ ] Thêm **BoxCollider2D** (IS Trigger ✅)
- [ ] Thêm **Projectile** script
- [ ] Kéo Projectile gameobject vào **Assets/Prefabs/Projectile.prefab**
- [ ] Xóa Projectile gameobject từ Hierarchy

---

## ✨ Phase 5: Setup XPOrb Prefab

- [ ] Tạo gameobject "XPOrb" (nhỏ Circle sprite)
- [ ] Thêm **SpriteRenderer** component
- [ ] Thêm **Rigidbody2D** (Body Type: Dynamic, Gravity: 0)
- [ ] Thêm **CircleCollider2D** (IS Trigger ✅)
- [ ] Thêm **XPOrb** script
- [ ] Kéo XPOrb gameobject vào **Assets/Prefabs/XPOrb.prefab**
- [ ] Xóa XPOrb gameobject từ Hierarchy

---

## ⚙️ Phase 6: Setup Manager Gameobject

### GameManager
- [ ] Tạo empty gameobject "GameManager"
- [ ] Thêm **GameManager** script
- [ ] Assign **UIManager** gameobject vào GameManager.uiManager
- [ ] Assign **EnemySpawner** gameobject vào GameManager.enemySpawner
- [ ] Assign **Knight** gameobject vào GameManager.knight

### EnemySpawner
- [ ] Tạo empty gameobject "EnemySpawner"
- [ ] Thêm **EnemySpawner** script
- [ ] Kéo **Enemy.prefab** vào EnemySpawner.enemyPrefab

---

## 🔗 Phase 7: Assign Prefabs & References

### Knight References
- [ ] Chọn Knight gameobject
- [ ] Kéo **Projectile.prefab** vào KnightController.projectilePrefab
- [ ] Kéo **ShootPoint** child vào KnightController.shootPoint

### Enemy Prefab References
- [ ] Mở Enemy.prefab để edit
- [ ] Kéo **XPOrb.prefab** vào EnemyController.xpOrbPrefab

### Verify Colliders
- [ ] Knight collision: **NOT Trigger** ✅
- [ ] Enemy collision: **NOT Trigger** ✅
- [ ] Projectile collision: **IS Trigger** ✅
- [ ] XPOrb collision: **IS Trigger** ✅

---

## 🎨 Phase 8: Setup Canvas & UI

### Create Canvas
- [ ] Tạo Canvas (sẽ tự tạo từ Panel)
- [ ] Rename thành "MainCanvas"

### Health Panel
- [ ] Tạo Panel "HealthPanel" (trên trái)
- [ ] Tạo Image child "HealthBarFill" (màu xanh)
- [ ] Tạo Text child "HealthText"
- [ ] Assign **HealthBarFill** vào UIManager.healthBar
- [ ] Assign **HealthText** vào UIManager.healthText

### XP Panel
- [ ] Tạo Panel "XPPanel" (dưới HealthPanel)
- [ ] Tạo Image child "XPBarFill" (màu vàng)
- [ ] Tạo Text child "XPText"
- [ ] Assign **XPBarFill** vào UIManager.xpBar
- [ ] Assign **XPText** vào UIManager.xpText

### Level & Score
- [ ] Tạo Text "LevelText" (góc trên phải)
- [ ] Tạo Text "ScoreText" (giữa trên)
- [ ] Tạo Text "EnemyCountText" (dưới level)
- [ ] Assign các Text vào UIManager

### Upgrade Menu Panel
- [ ] Tạo Panel "UpgradeMenuPanel" (che toàn màn hình)
- [ ] Tạo Title text "Choose an Upgrade!"
- [ ] Tạo 3 Button (UpgradeButton0, 1, 2)
- [ ] Tạo 3 Text cho descriptions
- [ ] Assign **UpgradeMenuPanel** vào UIManager.upgradeMenuPanel
- [ ] Assign **Buttons[3]** vào UIManager.upgradeButtons
- [ ] Assign **Descriptions[3]** vào UIManager.upgradeDescriptions

### Game Over Panel
- [ ] Tạo Panel "GameOverPanel" (che toàn màn hình)
- [ ] Tạo Text "GAME OVER"
- [ ] Tạo Text "TimeText"
- [ ] Tạo Text "LevelText"
- [ ] Tạo Button "RestartButton"
- [ ] Assign **GameOverPanel** vào UIManager.gameOverPanel
- [ ] Assign **TimeText** vào UIManager.gameOverTimeText
- [ ] Assign **LevelText** vào UIManager.gameOverLevelText
- [ ] Assign **RestartButton** vào UIManager.restartButton

---

## 📹 Phase 9: Setup Camera

- [ ] Chọn Main Camera
- [ ] Đặt Position: (0, 0, -10)
- [ ] Đặt Size: 5 (hoặc thích hợp)
- [ ] Thêm **CameraFollower** script
- [ ] Assign **Knight** gameobject vào CameraFollower.target

---

## 🏷️ Phase 10: Tags & Layers

- [ ] Tạo Tag "Player"
- [ ] Gắn tag "Player" cho **Knight** gameobject
- [ ] (Optional) Tạo Layer "Enemy"
- [ ] (Optional) Gắn Layer "Enemy" cho **Enemy.prefab**

---

## 🧪 Phase 11: Pre-Flight Test

### Core Mechanics
- [ ] ▶️ Nhấn Play trong Unity
- [ ] Knight di chuyển được (WASD/Arrow)
- [ ] Knight sprite xoay trái/phải đúng
- [ ] Enemy spawn quanh Knight
- [ ] Enemy di chuyển về phía Knight
- [ ] Knight tự động bắn enemy gần nhất
- [ ] Projectile trúng enemy, enemy chết
- [ ] Enemy rơi XP Orb khi chết
- [ ] XP Orb tự hút về Knight

### UI Mechanics
- [ ] HP Bar cập nhật khi Knight mất máu
- [ ] XP Bar cập nhật khi collect XP
- [ ] Level hiển thị đúng
- [ ] Score (Time) tăng
- [ ] Enemy Count cập nhật

### Upgrade & Game Over
- [ ] Khi XP = 100/100, menu nâng cấp xuất hiện
- [ ] Game tạm dừng (Time.timeScale = 0)
- [ ] Chọn upgrade, game resume
- [ ] Stat tăng lên (speed / damage / fire rate)
- [ ] Khi Knight HP = 0, Game Over screen xuất hiện
- [ ] Nút Restart hoạt động

---

## 🎯 Phase 12: Fine-tuning

### Performance
- [ ] Game chạy smooth (FPS > 30)
- [ ] Không có lag spike
- [ ] Nếu lag: Giảm maxEnemiesOnScreen hoặc spawn rate

### Balancing
- [ ] Độ khó tăng hợp lý
- [ ] Enemies không quá mạnh/yếu
- [ ] Upgrade values hợp lý
- [ ] Survival time có ý nghĩa

### Polish (Optional)
- [ ] Thêm sprites thực (không dùng Square/Circle)
- [ ] Thêm colors & effects
- [ ] Thêm sound effects (FX)
- [ ] Thêm background music

---

## 📋 Final Checklist

- [ ] **Tất cả scripts đã tạo** (8/8)
- [ ] **Knight setup xong** (7/7 items)
- [ ] **Enemy prefab xong** (7/7 items)
- [ ] **Projectile prefab xong** (7/7 items)
- [ ] **XPOrb prefab xong** (7/7 items)
- [ ] **GameManager setup xong** (5/5 references)
- [ ] **Canvas & UI xong** (Tất cả panels)
- [ ] **Camera setup xong** (2/2 items)
- [ ] **Tags gắn xong** (Knight = "Player")
- [ ] **Pre-flight test hoàn tất** (Tất cả mechanics)
- [ ] **Game có thể chơi được** ✅

---

## 🎉 Khi Hoàn Tất

Nếu tất cả ✅ được check:

1. **Lưu Scene** (Ctrl+S)
2. **Build & Test** (File > Build & Run)
3. **Customize thêm** nếu muốn (sprites, sounds, etc.)
4. **Share với bạn bè** để test play!

---

**Good luck! You've got this! 🚀🎮**
