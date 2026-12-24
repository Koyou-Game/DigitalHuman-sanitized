# MakRadius 圆形裁剪修正说明

## 问题

调 **MakRadius** 时，只感觉整体透明度在变，**没有把波纹裁成圆形**，圆边界不随 MakRadius 移动。

## 原因

圆形遮罩的 **Smoothstep** 的 **In** 必须用 **归一化半径**：`半径 / MakRadius`。  
这样「半径 = MakRadius」时 In=1，圆边界才由 MakRadius 决定。

若 In 接的是别的量（例如某个减法结果再除 MakRadius），改 MakRadius 只会改变透明度曲线，**不会移动圆边界**。

## 已做修改（FaceRippleSg）

图中已把接到「圆形遮罩 Smoothstep」前那一颗 **Divide** 的 **A 口**改掉：

- **之前**：A = 某 Subtract 输出 → In 与真实半径不成比例，圆不随 MakRadius 变化。
- **现在**：A = **Polar Coordinates 的 R**（半径）→ In = **半径 / MakRadius**。

这样 **MakRadius 会真正控制圆形半径**，波纹被裁在圆内。

## 边缘是「柔边」还是「硬边」

- 当前用 **Smoothstep + Alpha**，所以圆边是**柔边**（羽化），由 **MakeFeather** 控制过渡带宽度。
- 想要**硬边裁剪**（圆外完全不见）：
  - 把 **MakeFeather** 调得很小（如 0.01～0.02），或
  - 在 Surface 选项里开启 **Alpha Clip**，并用 Step 或很窄的 Smoothstep 得到 0/1 遮罩接到 Alpha Clip Threshold 的输入。

## 小结

| 项目     | 说明 |
|----------|------|
| 修正内容 | 圆形遮罩 Smoothstep 的 In 改为 **半径（Polar R）/ MakRadius** |
| 效果     | MakRadius 会正确裁出圆形范围，而不只是改透明度 |
| 柔/硬边  | 仍由 MakeFeather 控制；要硬裁可减小 MakeFeather 或使用 Alpha Clip |
