# 🤔 Horde Survivor - FAQ & Troubleshooting

## ❓ Frequently Asked Questions

---

## 🔧 Setup Issues

### Q1: Sau khi tạo Knight, nó không di chuyển. Tại sao?

**A:** Có 3 nguyên nhân thường gặp:

1. **Rigidbody2D Body Type sai**
   - ✅ Phải là **Dynamic** (không phải Static)
   - Kiểm tra: Chọn Knight → Inspector → Rigidbody2D → Body Type

2. **Input bị disable**
   - ✅ Kiểm tra **ProjectSettings > Input Manager** có WASD không
   - Hoặc dùng **New Input System** (Preview)

3. **Script chưa gắn**
   - ✅ Kiểm tra Knight có component **KnightController** không
   - Nếu chưa, Add Component > Scripts > KnightController

**Fix:** Nếu vẫn không được, in debug:
```csharp
// Thêm vào KnightController.Update()
Debug.Log($"Input: {moveInput}");
```

---

### Q2: Knight bắn được nhưng đạn biến mất ngay, không trúng enemy. Tại sao?

**A:** Projectile bị xóa trước khi trúng. Kiểm tra:

1. **Lifetime quá ngắn**
   - Projectile.cs: `maxLifetime = 5f` có đủ không?
   - Hoặc tăng lên: `maxLifetime = 10f`

2. **Collider không đúng**
   - ✅ Projectile should have **CircleCollider** hoặc **BoxCollider**
   - ✅ **IS Trigger** phải ✅ (Checked)
   - ✅ Enemy ColliderAlso phải **NOT Trigger** để physics hoạt động

3. **Speed quá nhanh**
   - Nếu FPS thấp, đạn "bỏ qua" enemy (phase through)
   - Fix: Giảm `baseSpeed` từ 15 thành 10

4. **Enemy Prefab chưa assign**
   - ✅ Kiểm tra EnemyController đã gắn vào Enemy.prefab không

**Fix Code Test:**
```csharp
// Projectile.cs thêm:
private void OnTriggerEnter2D(Collider2D collision)
{
    Debug.Log($"Projectile hit: {collision.gameObject.name}");
    EnemyController enemy = collision.GetComponent<EnemyController>();
    if (enemy != null && !enemy.isDead)
    {
        Debug.Log("Damage applied!");
        // ... rest of code
    }
}
```

---

### Q3: Spawn Enemy, nhưng Knight không đẩu đốctương tự, EnemySpawner chưa được gắn vào GameManager?

**A:** Vâng, đó là vấn đề. Hai nguyên nhân:

1. **Enemy Prefab chưa assign**
   - Kéo Enemy.prefab vào **EnemySpawner.enemyPrefab**

2. **EnemySpawner không được tìm thấy**
   - Kiểm tra EnemySpawner gameobject có trong scene không
   - Kiểm tra có script **EnemySpawner** không

3. **Thời gian spawn**
   - `baseSpawnInterval = 2f` = cứ 2 giây spawn 1 lần
   - Nếu không thấy, xem Console

**Debug:**
```csharp
// Thêm vào EnemySpawner.Start()
Debug.Log($"Spawner initialized. Enemy Prefab: {enemyPrefab}");
```

---

### Q4: Knight tấn công được, nhưng enemy không chết. Tại sao?

**A:** Enemy nhận damage nhưng health > 0. Kiểm tra:

1. **Enemy HP quá cao**
   - Enemy default: `maxHealth = 1` (1 hit chết)
   - Nếu > 1, cần nhiều đạn để chết

2. **Projectile damage thấp**
   - Kiểm tra Projectile.baseDamage = nhiêu?
   - Default là 15, mà enemy max health = 1
   - Nên 1 đạn sẽ chết

3. **GameManager multiplier issue**
   - Nếu `projectileDamageBoost` khác 1, check tính toán

**Fix:** Thêm debug:
```csharp
// EnemyController.TakeDamage()
Debug.Log($"Enemy taking {damage} damage. Health: {currentHealth} → {currentHealth - damage}");
```

---

### Q5: Knight chạm enemy, nhưng không mất máu. Tại sao?

**A:** Collision không được detect. Kiểm tra:

1. **Tag "Player" chưa gắn**
   - ✅ Knight phải có tag "Player"
   - Enemy code check: `collision.CompareTag("Player")`
   - Nếu không có tag, lỗi!

2. **Collider settings sai**
   - Knight: BoxCollider2D (**NOT Trigger**)
   - Enemy: CircleCollider2D (**NOT Trigger**)
   - Cả hai phải **NOT Trigger** để physics collision hoạt động

3. **OnTriggerStay2D không được gọi**
   - Nếu dùng **Trigger**, phải dùng OnTriggerStay2D
   - Nếu dùng **Physics Collision**, phải dùng OnCollisionEnter2D

**Fix:**
```csharp
// EnemyController.cs sửa lại:
private void OnTriggerStay2D(Collider2D collision)
{
    Debug.Log($"Collision stay with: {collision.gameObject.name}");
    // ... rest of code
}
```

---

### Q6: UI không hiển thị. Tìm gốc?

**A:** Nhiều nguyên nhân có thể:

1. **Canvas không trong view**
   - Chọn Canvas, bấm Frame Selected (F key)
   - Hoặc kiểm tra position

2. **Text color = background color**
   - Text màu đen, nền cũng màu đen
   - Fix: Thay text color thành trắng

3. **Text không có content**
   - Kiểm tra placeholder text có không
   - Hoặc UIManager không gọi UpdateUI()

4. **UIManager không assign vào GameManager**
   - ✅ Kiểm tra GameManager.uiManager = UIManager gameobject
   - Nếu null, code không update UI

**Debug:**
```csharp
// Thêm vào UIManager.UpdateUI()
Debug.Log($"Updating UI. Health: {knight.GetCurrentHealth()}");
```

---

## 🎮 Gameplay Issues

### Q7: Độ khó tăng quá nhanh/chậm?

**A:** Tuỳ chỉnh trong **GameManager.cs**:

```csharp
public float difficultyScaleTime = 60f;              // Cứ 60s tăng 1 lần
public float difficultyIncreasePercentage = 0.2f;   // Tăng 20%
```

**Ví dụ:**
- **Người chơi muốn khó hơn:**
  ```csharp
  difficultyScaleTime = 30f;              // Cứ 30s tăng (nhanh gấp đôi)
  difficultyIncreasePercentage = 0.5f;    // Tăng 50% (hơn 20%)
  ```

- **Người chơi muốn dễ hơn:**
  ```csharp
  difficultyScaleTime = 120f;             // Cứ 120s tăng (chậm hơn)
  difficultyIncreasePercentage = 0.1f;    // Tăng 10% (ít hơn)
  ```

---

### Q8: Tôi muốn enemy mạnh hơn. Phải sửa gì?

**A:** Sửa **EnemyController.cs** (trong Enemy.prefab):

```csharp
// Hiện tại (mặc định)
public int maxHealth = 1;           // 1 HP
public int damageToPlayer = 10;     // Damage tới Knight
public float baseSpeed = 2f;        // Tốc độ

// Mạnh hơn
public int maxHealth = 3;           // Cần 3 đạn để chết
public int damageToPlayer = 20;     // Damage tăng gấp đôi
public float baseSpeed = 3f;        // Tốc độ tăng
```

---

### Q9: Nâng cấp không hoạt động?

**A:** Check:

1. **Menu nâng cấp không xuất hiện**
   - Kiểm tra XP có đầy không (XP = 100/100)
   - Kiểm tra Game Manager có call `LevelUp()` không

2. **Menu xuất hiện nhưng không chọn được**
   - Kiểm tra button có listener không
   - Code mặc định là listener được add trong UIManager.Start()

3. **Chọn upgrade, nhưng không có effect**
   - Kiểm tra `GameManager.ApplyUpgrade()` có thực hiện code không
   - Thêm debug: `Debug.Log($"Upgrade applied: {upgradeIndex}");`

---

### Q10: Game khá lag. Tôi phải tối ưu hóa?

**A:** Vâng, thử những trick này:

1. **Giảm số lượng enemy**
   ```csharp
   // EnemySpawner.cs
   public int maxEnemiesOnScreen = 50;  // Từ 100 sang 50
   ```

2. **Giảm spawn rate**
   ```csharp
   public float baseSpawnInterval = 3f;  // Từ 2 sang 3
   public int baseSpawnCount = 1;        // Giữ là 1
   ```

3. **Optimize physics**
   - Rigidbody2D: Body Type = Kinematic (nếu không cần physics)
   - Giảm Collision checks

4. **Cách đơn giản nhất: Giảm Graphics**
   - Nếu trong editor lag, check Scene view anti-aliasing

---

## 🎨 Customization Questions

### Q11: Tôi muốn thêm enemy type khác (không chỉ Slime)?

**A:** Bạn chỉ cần:

1. **Tạo Enemy Prefab khác**
   - Copy Enemy.prefab → Enemy_Goblin.prefab
   - Thay sprite
   - Tuỳ chỉnh health/damage nếu muốn

2. **Thêm logic spawn random**
   ```csharp
   // EnemySpawner.cs
   GameObject[] enemyPrefabs = { slimePrefab, goblinPrefab };
   GameObject selected = enemyPrefabs[Random.Range(0, enemyPrefabs.Length)];
   Instantiate(selected, spawnPos, Quaternion.identity);
   ```

---

### Q12: Tôi muốn thêm power-ups?

**A:** Tương tự như XPOrb:

1. **Tạo PowerUpOrb.cs**
   ```csharp
   public class PowerUpOrb : MonoBehaviour
   {
       public int powerUpType; // 0 = Speed Boost, 1 = Invincible, etc.
       
       private void OnTriggerEnter2D(Collider2D collision)
       {
           if (collision.CompareTag("Player"))
           {
               GameManager.Instance.ApplyPowerUp(powerUpType);
               Destroy(gameObject);
           }
       }
   }
   ```

2. **Enemy rơi random power-up**
   - Thay vì luôn rơi XP, random rơi PowerUpOrb

---

### Q13: Tôi muốn thêm boss?

**A:** Tạo BossController.cs tương tự EnemyController:

```csharp
public class BossController : MonoBehaviour
{
    public int maxHealth = 50;      // HP cao hơn
    public int damageToPlayer = 30;
    public float baseSpeed = 1f;    // Chậm hơn
    
    // Boss có thêm:
    public int xpReward = 500;      // XP đơi
    public float shootCooldown = 0.5f;
    
    // Boss bắn projectile về phía Knight
}
```

---

## 🐛 Other Issues

### Q14: Console có error "NullReferenceException"?

**A:** Có 1 object chưa được assign. Debug:

```csharp
// Ví dụ: GameManager.cs
if (uiManager == null)
    Debug.LogError("UIManager not assigned in GameManager!");
```

**Kiểm tra:**
- GameManager.uiManager assigned chưa?
- EnemySpawner.enemyPrefab assigned chưa?
- KnightController.projectilePrefab assigned chưa?
- Knight.shootPoint assigned chưa?

---

### Q15: Game freeze hình ảnh, nhưng chạy sử lý phía sau?

**A:** `Time.timeScale = 0` chưa được reset. Check:

```csharp
// GameManager.cs
// Khi lên cấp: Time.timeScale = 0f;
// Khi chọn upgrade: Time.timeScale = 1f;

// Nếu crash ở menu nâng cấp, có thể chưa reset
```

**Fix:** Thêm fail-safe:
```csharp
void OnDestroy()
{
    Time.timeScale = 1f; // Đảm bảo luôn resume
}
```

---

### Q16: Game bị crash khi nâng cấp?

**A:** Kiểm tra Button listener:

```csharp
// UIManager.cs Start()
for (int i = 0; i < upgradeButtons.Length; i++)
{
    if (upgradeButtons[i] == null)
    {
        Debug.LogError($"Upgrade button {i} is not assigned!");
        continue;
    }
    
    int index = i;
    upgradeButtons[i].onClick.AddListener(() => OnUpgradeButtonClicked(index));
}
```

---

## 💡 Performance & Optimization

### Q17: Làm sao để giảm draw calls?

**A:**
1. **Use sprite atlas** - Group sprites thành 1 atlas
2. **Batch rendering** - Dùng cùng material
3. **LOD system** - Reduce quality từ xa
4. **Decrease resolution** - Giảm canvas resolution

---

### Q18: Cách nào để optimize memory?

**A:**
1. **Object Pooling** - Reuse enemy instead of Instantiate/Destroy
2. **Unload unused assets**
3. **Compress sprites** (nếu không cần quality cao)
4. **Use OnDemand scene loading**

---

### Q19: Làm sao để tăng FPS?

**A:**
- Giảm enemy count
- Reduce particle effects
- Simplify enemy AI
- Use lower resolution textures
- Disable vsync (nếu not needed)

---

## 📞 Still Have Questions?

1. **Check README.md** - General overview
2. **Check QUICK_REFERENCE.md** - Cheat sheet
3. **Check SETUP_GUIDE.md** - Detailed setup
4. **Read script comments** - Mỗi script có comment
5. **Debug with Console** - `Debug.Log()` là bạn của bạn

---

**Happy debugging! 🎮✨**
