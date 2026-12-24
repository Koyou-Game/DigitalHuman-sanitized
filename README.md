# DigitalHuman

```shell
git clone --recurse-submodules git@github.com:Koyou-Game/DigitalHuman-sanitized.git

git submodule update --init --recursive
```

# Usage

把这两个先打开

1. C:\Applications\ComfyUI_windows_portable\run_nvidia_gpu.bat
2. FasterLivePortrait 的 backend.bat

# Todo list

- [ignore] Unity + FasterLivePortrait
    - 未使用 视频流
    - 未使用 实现将LivePortrait模型转为Onnx模型，使用onnxruntime-gpu在RTX 3090上的推理速度约为 70ms/帧（～12 FPS）
    - LivePortrait 连接性 小绿点显示
- [ignore] 现在远程的Chat的语音长度是60s，这里播放是会一直触发LivePortrait，要优化
- [x] 新UI
- [x] 聊天页面怎么跳转结果页面
- 肖像生成中时，怎么同步进度
- 聊天时人头对不上
- 没说话时，也在一直调用LivePortrait，优化一下
- Result的页面问大模型，让它生成文案
- [x] 提示词还要改
  - 主色调： color #D952AA
    主体描述：生成一个短发女孩，表情恐惧，脸颊暖色且脸颊通红，人物肤色暖色
    场景描述：在一片朦胧的渐变色的环境里，纯色色调： color #D952AA，上面有大大小小的水彩画的三角形，多个大大小小的三角形，极简，四散在画面上错落有致
    定义风格：水彩风格，水渍明细，水彩笔触明显，粗颗粒，朦胧感，梦幻风格，充满童趣，很温馨，主色调： color #D952AA，背景色和主题色保持一致
    镜头语言：中景，女孩半身像，正面 ，
    氛围词： 梦幻
    细节修饰： 模糊，虚实关系
- SubjectInfo 缓存
- 聊天文字长度
- LivePortrait实时性

# References

- [ULip绑定BlendShape FREE Lipsync plugin that EVERYONE should use!](https://www.youtube.com/watch?v=k5CtTsIKwE4)
- Unity + FasterLivePortrait
    - [Let's build a Real-Time Face Animation Tool using Unity, LivePortrait AI & Proxy 3D models](https://www.youtube.com/watch?v=dlbGIwlk1rE&t=244s)
    - [ColorfulCodingCommunity/AICharRig-Studio](https://github.com/ColorfulCodingCommunity/AICharRig-Studio)
    - [olorfulCodingCommunity/AICharRigTool-FasterLivePortrait](https://github.com/ColorfulCodingCommunity/AICharRigTool-FasterLivePortrait)
- [情绪-Figma](https://www.figma.com/design/ypyoLmJG9DiHfIJjcWAqlv/%E6%83%85%E7%BB%AA?node-id=30-82&p=f&t=tzBjg1vly0zffWnc-0) 
- [讯飞控制台](https://console.xfyun.cn/services/bm4)
  - https://www.xfyun.cn/doc/spark/Web.html#_1-%E6%8E%A5%E5%8F%A3%E8%AF%B4%E6%98%8E