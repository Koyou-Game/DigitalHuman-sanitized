# Git 更新后 Unity 包解析错误修复说明

## 问题原因
执行 git pull 后，Unity 提示「Project has invalid dependencies」（项目存在无效依赖）。包解析失败后，**com.unity.ugui**（提供 UnityEngine.UI / EventSystems）不会被加载。TextMeshPro 依赖 UGUI，所以会出现 CS0234、CS0246 等报错。

## 修复步骤（按顺序操作）

### 1. 清理包与编译缓存
1. **完全关闭 Unity。**
2. 在项目目录 `DigitalHuman` 下删除：
   - `Packages\packages-lock.json`（让 Unity 根据 manifest 重新解析依赖）
   - `Library\ScriptAssemblies`（包修好后强制重新编译）
   - （可选）`Library\PackageCache`（避免用到旧的包缓存）
3. **重新打开 Unity 项目。**  
   等待 Unity 重新解析包并完成导入。

### 2. 若仍有错误——检查包管理器
- 打开 **Window → Package Manager（包管理器）**
- 看是否有包显示黄色警告或「Invalid」/「解析失败」
- 若有 **Resolve（解析）** 或 **Reset to defaults（恢复默认）** 按钮，点一下
- 若项目使用 **packages.unity.cn**（国内镜像）且无法访问，可改用默认源：
  - **Edit → Project Settings → Package Manager**
  - 将 **Registry** 改为默认的 **Unity Registry** 等

### 3. 若仍未恢复——手动确保 UGUI
你的 `Packages\manifest.json` 里已有 `"com.unity.ugui": "2.0.0"`。若完成步骤 1 后仍缺失：
- 在 **Package Manager** 中切换到 **Unity Registry**
- 搜索 **TextMeshPro** 和 **Unity UI (UGUI)**，按需重新安装或 **Update**

完成步骤 1 后，只要包解析成功，UI/EventSystems 和 TextMeshPro 相关错误通常会消失。
