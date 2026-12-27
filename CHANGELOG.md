# 修复记录

## v1.0.1

- 修复 `:help rtlvim` 帮助索引定位，打开后跳转到中文手册入口。
- 修复 gVim 的 Help 菜单项转义，使 RTLVIM User Manual 正确注册。
- 调整内置帮助示例的高亮配置，避免载入 Vim 与 Vim9 示例时重复定义语法同步规则。
- 验证现在检查帮助文件名、入口行与 Vim 错误状态。最小 Verilog、SystemVerilog 工程及卸载回归通过。

## v1.0.0

- 发布首个 Windows x64 离线安装包，集成 RTL 编辑功能、Ctags、右键菜单与中文手册。
