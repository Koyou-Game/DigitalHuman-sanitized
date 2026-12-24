# Shader Graph 全部无法识别 — 紧急修复指南

**症状**：所有 `.shadergraph` 文件都打不开，双击没反应，或显示“无法识别”。

---

## 🚨 紧急修复（按顺序，每一步都试）

### ⚡ 方法 1：强制重新导入 Shader Graph 包（最有效）

1. **关闭 Unity 编辑器**（完全关闭，不是最小化）

2. **重新登录 Unity Hub**
   - 打开 Unity Hub
   - 右上角头像 → **Sign Out**
   - 重新 **Sign In**

3. **删除 Library 文件夹**（强制 Unity 重新导入所有资源）
   - 在项目根目录 `f:\grduateProject\DigitalHuman\` 找到 **Library** 文件夹
   - **删除整个 Library 文件夹**（不会丢失你的资源，Unity 会重新生成）
   - **注意**：第一次打开会慢，需要重新导入所有资源

4. **重新打开 Unity 项目**
   - Unity Hub → 打开项目
   - 等待 Unity 编辑器完全打开（右下角有导入进度）

5. **检查 Package Manager**
   - **Window → Package Manager**
   - 左上角选 **In Project**
   - 搜 **Shader Graph**，应该显示“已安装 12.1.11”
   - 如果显示“未安装”或“错误”，继续下一步

6. **重新安装 Shader Graph**
   - Package Manager 左上角选 **Unity Registry**
   - 搜 **Shader Graph**
   - 点 **Remove**（如果显示 Remove）
   - 再点 **Install**（重新安装）
   - 等待下载和导入完成

7. **重启 Unity**
   - 关闭 Unity，重新打开项目

8. **测试**
   - 双击一个 `.shadergraph` 文件，应该能打开

---

### ⚡ 方法 2：检查 Unity 版本兼容性

**Shader Graph 12.1.11 需要 Unity 2022.2 或更高版本**

1. 在 Unity Hub 里，看你的 Unity 版本号（例如 2022.2.0f1）

2. 如果 Unity 版本是 **2022.2 或更高**：
   - 继续方法 1

3. 如果 Unity 版本**低于 2022.2**（例如 2021.3、2020.3）：
   - 需要降级 Shader Graph 版本
   - 打开 `Packages/manifest.json`
   - 把这两行改成兼容版本：
     ```json
     "com.unity.render-pipelines.universal": "12.0.0",
     "com.unity.shadergraph": "12.0.0"
     ```
   - 保存文件
   - 重新打开 Unity，等待包管理器自动更新

**版本对应表**：
- Unity 2022.2+ → Shader Graph 12.1.x
- Unity 2021.3 → Shader Graph 12.0.x
- Unity 2020.3 → Shader Graph 10.x

---

### ⚡ 方法 3：手动修复 manifest.json

如果方法 1 和 2 都不行：

1. **关闭 Unity 编辑器**

2. 打开 `Packages/manifest.json`

3. **确保有这两行**（版本号要匹配）：
   ```json
   "com.unity.render-pipelines.universal": "12.1.11",
   "com.unity.shadergraph": "12.1.11"
   ```

4. **如果版本号是 `file:` 或 `git:` 开头**，改成具体版本号：
   ```json
   "com.unity.shadergraph": "12.1.11"
   ```

5. **保存文件**

6. **删除 Library 文件夹**（强制重新导入）

7. **重新打开 Unity**

---

### ⚡ 方法 4：检查 Console 错误

1. 打开 Unity 编辑器（即使 Shader Graph 打不开）

2. 看底部 **Console 窗口**（Window → General → Console）

3. **找红色错误**，特别是：
   - "Shader Graph" 相关的错误
   - "Package" 相关的错误
   - "Import" 相关的错误

4. **把错误信息告诉我**，我可以帮你具体解决

---

### ⚡ 方法 5：重新安装 Unity（最后手段）

如果以上都不行：

1. **备份项目**（复制整个项目文件夹到别的地方）

2. 在 Unity Hub 里：
   - 找到你用的 Unity 版本
   - 点 ⚙️ → **Remove**（删除）
   - 重新 **Install** 这个版本

3. 重新打开项目

---

## 📋 诊断检查清单

在尝试修复前，先确认这些：

- [ ] **Unity Hub 是否已登录**（右上角头像显示你的账户）
- [ ] **Unity 版本是多少**（在 Unity Hub 里看，例如 2022.2.0f1）
- [ ] **manifest.json 里是否有 Shader Graph**（应该有 `"com.unity.shadergraph": "12.1.11"`）
- [ ] **Console 窗口有没有红色错误**（Window → General → Console）
- [ ] **Package Manager 里能看到 Shader Graph 吗**（Window → Package Manager → In Project → 搜 Shader Graph）

---

## 🔍 快速诊断命令（在 Unity 编辑器里）

1. **Window → Package Manager**
   - 左上角选 **In Project**
   - 搜 **Shader Graph**
   - 看状态：
     - ✅ "已安装 12.1.11" → 包已安装，可能是编辑器问题
     - ❌ "未安装" → 包没安装，需要安装
     - ⚠️ "错误" → 包损坏，需要重新安装

2. **Window → General → Console**
   - 看有没有红色错误
   - 搜索 "shadergraph" 或 "package"

3. **双击一个 .shadergraph 文件**
   - 如果打不开，看 Console 有什么错误

---

## 💡 最可能的原因和解决方案

### 原因 1：授权问题导致包没下载（90% 的情况）
**解决**：重新登录 Unity Hub + 删除 Library + 重新打开 Unity

### 原因 2：Unity 版本和 Shader Graph 版本不匹配
**解决**：检查 Unity 版本，降级或升级 Shader Graph 到兼容版本

### 原因 3：Library 文件夹损坏
**解决**：删除 Library 文件夹，让 Unity 重新生成

### 原因 4：包文件损坏
**解决**：Package Manager 里 Remove 再 Install Shader Graph

---

## 🆘 如果还是不行

1. **告诉我你的 Unity 版本号**（在 Unity Hub 里看）
2. **告诉我 Console 里的错误信息**（复制红色错误）
3. **告诉我 Package Manager 里 Shader Graph 的状态**（已安装/未安装/错误）

我可以根据具体情况帮你解决。

---

## ⚠️ 重要提示

- **删除 Library 文件夹不会丢失你的资源**（Assets 文件夹里的东西都在）
- **第一次重新打开会慢**（Unity 需要重新导入所有资源，可能需要 5-10 分钟）
- **备份项目**（如果担心，先复制整个项目文件夹）

**先试方法 1**（删除 Library + 重新登录 + 重新打开），这是最有效的。
