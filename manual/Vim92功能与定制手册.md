# Vim 9.2 功能、使用与定制手册

本手册针对 `C:\vim_packet\Vim\vim92` 当前安装与迁移配置。所有说明基于本机配置、插件源码、实际加载清单和 Vim 9.2 本地帮助。旧 vim81 仅作为历史来源，不需要修改。

**源码审查修订版（2026-10-12）：**先读第 16 节的审查结论，再按第 17 节窗口操作、第 18 节 Verilog 实例、第 19 节有效配置、第 20 节定制指南使用。第 14、15 节是批量生成的命令入口卡，不能代替复杂命令的完整前置条件；经实际输出确认的细节以第 16–22 节为准。所有功能都给出来源，未做端到端验证的能力明确标记。

快速定位（在编辑器里搜索对应章节标题）：

- 第 1–4 节：统计范围、基本操作、内置能力、当前快捷键。
- 第 5–9 节：插件概览、Verilog、编译现状、定制、自查。
- 第 10 节：Ctags 从创建索引到跳转的完整流程。
- 第 11–15 节：全部 119 用户命令速查及操作卡、常用内置命令、组件入门。
- 第 16–18 节：源码审查结论、窗口内专用操作、Verilog 实际输入输出。
- 第 19–21 节：有效设置、可维护定制、按任务的操作路线与排错。
- 第 22 节：验证证据、完整性边界、维护与修改范围。

阅读时先看命令表中的“所属组件”，再按“使用方法”操作。组件完整工作流程见第 13 节；用户命令逐条说明见第 11 节。**输入命令的地方统一是 Vim：先按 Esc，再按冒号，输入命令并回车。** 示例中的目录、文件名和符号名要替换为自己的工程内容。PowerShell 中执行外部工具无需 `:!`，例如 `ctags -R`；Vim 中则写 `:!ctags -R`。

**按图片形式阅读命令：**第 14 节将全部 119 个用户命令逐条展开为“组件归属 → 各部分含义 → 代码示例 → 使用说明”，并以 `:!ctags -R` 开篇；第 15 节以同样形式整理 98 组常用内置命令。第 11、12 节保留为速查表。可以用编辑器搜索完整命令名定位对应操作卡。

## 1. 统计口径与完整清单

Vim 功能可按任务、命令、选项或编译能力统计，数量并不相同。本手册按 **20 类内置能力、13 个用户组件、4 类自定义自动化** 整理；同一组件的别名不重复算作组件。所有内置命令和实际加载入口另附完整清单，避免仅列常用快捷键而遗漏能力。

| 清单 | 内容与用途 |
|---|---|
| [Vim全部内置命令索引](Vim全部内置命令索引.txt) | 各模式及 Ex 命令的完整官方索引；在 Vim 用 `:help index` 阅读 |
| [Vim内置命令速查](Vim内置命令速查.txt) | 官方操作速查；`:help quickref` |
| [版本与编译能力](版本与编译能力.txt) | 当前可执行文件的全部 `+`/`-` 特性；`/dyn` 表示还需要动态库 |
| [当前设置](当前设置.txt) | 当前非默认选项；全部选项用 `:set all`，单项来源用 `:verbose set 选项?` |
| [已加载命令](已加载命令.txt) | 普通文件启动后全部用户命令，含参数要求及实际定义 |
| [Verilog命令](已加载命令-Verilog.txt) | Verilog 插件加载后的命令清单 |
| [普通文件快捷键](快捷键-普通文件.txt) | 启动时实际映射与缩写 |
| [Verilog快捷键](快捷键-Verilog加载后.txt) | Verilog 加载后的实际映射 |
| [自动事件](自动事件.txt) | 所有实际注册的自动操作 |
| [加载脚本](加载脚本.txt) | 配置、插件、内置库加载来源 |
| [插件源码功能索引](插件源码功能索引.txt) | 函数、命令、菜单的源码入口，含内部函数；内部函数不等于用户功能 |

统计快照来自一次干净启动，缓冲区专用映射随打开的插件窗口变化。当前配置设有多次赋值，最后赋值或最后加载的映射优先。

本次实际统计：普通文件启动后 **118 个用户命令、167 条映射记录**；加载 Verilog 后 **119 个用户命令、173 条映射记录**。命令数包含别名及 Vim 自带插件的命令；映射记录包含内部 `<Plug>`/`<SNR>` 入口和模式记录，不等于独立功能数。命令补全共列出 716 个入口（含内置及用户命令），不计作功能总数。机器可读数字见 `统计数字.json`。

### 13 个用户组件

| 组件 | 功能 | 使用入口 |
|---|---|---|
| Vundle | 插件声明、安装、更新、清理、列表、帮助生成 | `:PluginList` 等 |
| Tabular | 正则驱动的文本列对齐、对齐模式与流水线 | `:Tabularize` |
| TagList | 当前文件符号列表、跳转、更新、会话 | `:TlistToggle` |
| BufExplorer | 缓冲区列表、切换、排序、删除 | `:BufExplorer` |
| WinManager | 组合文件浏览器与缓冲区侧栏 | `:WMToggle` |
| Indent-Guides | 缩进层级辅助线 | `:IndentGuidesToggle` |
| automatic-for-Verilog | 自动端口、实例、信号定义、RTL 树、绘图、模板 | Verilog 菜单、Shift+F1/F2/F3 |
| NERDCommenter | 注释与反注释、块注释、对齐 | Backspace、`\cc` 等 |
| NERDTree | 树状文件浏览、书签、文件操作 | Ctrl+N |
| AutoComplPop | 输入时自动触发 Vim 补全 | `:AcpEnable` |
| EasyAlign | 交互式/命令式对齐 | `:EasyAlign` |
| rainbow | 多层括号着色 | `:RainbowToggle` |
| vlog_inst_gen | 从模块声明生成实例 | `,ig`、`,im` |

此外，**Universal Ctags** 是独立的标签工具；**vim-repeat** 是注释插件的重复操作依赖。目录中的 `taglist`、`bufexplorer` 等重复副本不表示额外已启用的功能。`miniBufExpl*` 变量没有对应的 MiniBufExplorer 插件，因此不算已启用组件。

4 类自定义自动化：新建源文件头、日期/Verilog header 模板、括号与 begin/end 输入辅助、编译/调试函数及组合对齐函数。

## 2. 操作规则

普通模式按 Esc 进入，用于移动和执行快捷键；`i` 进入插入模式；`v` 按字符选择，`V` 按行选择，Ctrl+V 按列选择；`:` 输入命令，回车执行。

`Ctrl+N` 表示同时按键；`,ig` 表示依次按逗号、i、g；`\w` 表示反斜杠后按 w。当前没有显式设置 `mapleader`，默认 Leader 是反斜杠。下面未标注模式的快捷键均按普通模式使用。

任何命令不确定时，输入 `:help 主题`，在帮助链接上按 Ctrl+] 跳转，Ctrl+O 返回，`:q` 关闭帮助窗口。例如 `:help :substitute`、`:help 'shiftwidth'`。

## 3. 20 类内置能力

| 类别 | 使用方法与典型例子 | 完整帮助 |
|---|---|---|
| 1. 文件打开与保存 | `:e 文件`、`:w`、`:saveas 新文件`、`:q`、`:wq`；`:q!` 放弃修改 | `:help editing` |
| 2. 移动与定位 | h/j/k/l、w/b、0/$、gg/G、`42G`、`%` 匹配括号、`gf` 打开光标处文件 | `:help motion.txt` |
| 3. 编辑与文本对象 | `dd` 删除行、`yy` 复制行、`p` 粘贴、`ciw` 改单词、`ci"` 改引号内文本、`>`/`<` 缩进 | `:help change.txt`、`:help text-objects` |
| 4. 选择与块编辑 | v/V/Ctrl+V；块选多行后 `I` 插入，再 Esc；可批量插入前缀 | `:help visual.txt` |
| 5. 撤销与历史 | `u` 撤销、Ctrl+R 重做、`:earlier 5m` 回到五分钟前、`:undolist` | `:help undo.txt` |
| 6. 搜索与正则 | `/词`、`?词`、n/N、`*` 搜光标单词、`:noh` 清除高亮 | `:help pattern.txt` |
| 7. 替换与行批处理 | `:%s/old/new/c` 全文件逐项确认；`:g/模式/d` 删除匹配行；`:v/模式/d` 保留匹配行 | `:help :s`、`:help :global` |
| 8. 寄存器与剪贴板 | `"ay` 保存到 a 寄存器、`"ap` 粘贴；`"+y`/`"+p` 系统剪贴板 | `:help registers` |
| 9. 重复与宏 | `.` 重复修改；`qa` 开始录入 a 宏，q 结束，`@a` 回放，`10@a` 执行十次 | `:help repeat.txt` |
| 10. 缓冲区与参数列表 | `:ls`、`:b 编号`、`:bn`、`:bp`、`:bd`；`:args *.v` 后 `:argdo 命令` | `:help buffers`、`:help arglist` |
| 11. 分屏与标签页 | `:sp`、`:vsp 文件`；Ctrl+W 后 h/j/k/l 移动；`:tabnew`、gt/gT 切换标签页 | `:help windows.txt`、`:help tabpage.txt` |
| 12. 文件浏览 | `:Explore`、`:Vexplore` 或 F3；netrw 可浏览本地目录，远程访问需外部传输工具 | `:help netrw` |
| 13. 折叠 | `za` 切换、zc/zo 关闭/打开、zM/zR 全部关闭/打开；当前按缩进折叠且默认层级 30 | `:help fold.txt` |
| 14. 语法、文件类型和缩进 | `:set ft=verilog`、`:syntax on`、`gg=G` 全文件缩进；`:setlocal sw=2` 修改当前缓冲区 | `:help syntax.txt`、`:help filetype` |
| 15. 补全 | 插入模式 Ctrl+N/P 词补全、Ctrl+X Ctrl+F 文件名补全、Ctrl+X Ctrl+O 全能补全（需对应语言函数） | `:help ins-completion` |
| 16. 标签与代码导航 | `:tag 名称`、Ctrl+] 跳定义、Ctrl+T 返回；`:tselect 名称` 选择同名标签 | `:help tagsrch.txt` |
| 17. 项目查找和错误列表 | `:vimgrep /信号名/j **/*.v`，`:copen` 查看，`:cn`/`:cp` 跳转；`:make` 执行构建 | `:help quickfix.txt` |
| 18. 文件比较 | `:vert diffsplit 文件`，`]c`/`[c` 下一/上一差异，`:diffget`/`:diffput` 同步差异 | `:help diff.txt` |
| 19. 终端、任务与脚本 | `:terminal` 打开终端；Ctrl+W N 进入终端普通模式；`:!命令` 执行外部命令；Vimscript/Vim9、job/channel 可扩展 | `:help terminal`、`:help eval.txt`、`:help vim9` |
| 20. 环境与持久化工具 | `:mksession 文件` / `:source 文件` 保存恢复布局；标记 `ma`/`'a`；`:set spell` 拼写；编码、打印、加密等见帮助 | `:help session`、`:help mark`、`:help spell`、`:help print`、`:help encryption` |

更多专门能力包括命令行编辑、缩写、自动事件、菜单、键盘映射、帮助搜索、二进制编辑、远程服务、弹出窗口、文本属性、定时器、声音、多语言接口等。全部编译特性见附件；所有具体命令通过完整索引进入本地参考手册。Python/Lua/Perl/Ruby 等 `/dyn` 接口需要匹配的动态库，不能仅凭版本显示 `+` 就认定可直接执行。

**当前配置特别说明：**启用了 `gdefault`，`:s` 默认替换一行内所有匹配，加 `g` 反而切换为单次匹配；使用前可 `:set gdefault?` 确认。搜索当前区分大小写（后面的 `noic` 覆盖 `ignorecase`）。关闭了 swap、backup 和持久撤销，因此退出后的恢复能力有限。`autochdir` 会随当前文件改变工作目录，项目查找或生成 tags 前务必 `:pwd` 确认。

## 4. 当前自定义快捷键

| 模式/按键 | 行为与用法 |
|---|---|
| 普通/插入 Ctrl+S | 强制保存；普通模式保存后进入插入模式。只读等场景优先用明确的 `:w` |
| `\w` | 强制保存 |
| `\f` | 执行不带参数的 `:find`；通常没有可用目标，实际找文件用 `:find 文件名` |
| 插入 F1 | 插入当天日期 `YYYY-MM-DD`；普通 F1 的行为取决于窗口 |
| 可视 Ctrl+C | 复制选区到系统剪贴板 |
| F2 | 删除当前文件所有空行，包括只有空白的行；可用 u 撤销 |
| Ctrl+F2 | 填入 `:vert diffsplit `，继续输入比较文件路径并回车 |
| Alt+F2 | 新建标签页；可能受桌面快捷键拦截 |
| F3 | 在新标签页打开当前目录 |
| Ctrl+F3 | 尝试调用 `\be`（BufExplorer）；原映射带尾随空格，必要时直接 `:BufExplorer` |
| F5 | 调用 `CompileRunGcc()`；依赖编译器，见第 7 节 |
| C/C++ 的 `\` 后 Space | 保存并执行 `:make`，依赖构建工具 |
| `sft` | 将当前缓冲区文件类型设为 verilog |
| `tl` | 打开/关闭 TagList |
| `ct` | 在当前工作目录递归生成 tags 文件 |
| `wm` | 打开/关闭 WinManager |
| `.ig` / `\ig` | 切换缩进引导线 |
| `,ch` | 在光标所在显示列添加/移除 colorcolumn 参考线 |
| Ctrl+N | 文件树切换；插入模式的 Ctrl+N 仍是 Vim 补全 |
| 普通 Backspace | 切换注释；TagList 等专用窗口可能覆盖 |
| 插入 `)` / `]` | 若右侧已有同一符号则越过它，否则插入；没有自动创建左括号 |
| 插入 `begin` | 自动展开 begin/end 块；这是映射，会影响直接输入该单词 |
| 插入 `header` 后空格/回车 | 展开原有 Verilog 长文件头与模块框架，模板包含原公司/作者占位与固定日期 |

## 5. 插件逐项使用

### 文件树 NERDTree

Ctrl+N 打开。树中 Enter/o 打开文件或展开目录，s 垂直分屏、i 水平分屏、t 新标签页打开，r 刷新节点、R 刷新根目录、I 切换隐藏文件、m 打开文件操作菜单、? 查看当前版本快捷键。书签可用 `:Bookmark 名称`，`:NERDTreeFind` 定位当前文件。文件操作菜单中的删除会删除磁盘文件，要与 BufExplorer 的删除缓冲区区分。`:help NERDTree` 查看完整版本行为。

### 标签工具与 TagList

完整的 `:!ctags -R` 说明、工程操作示例及排错见第 10 节。已加载命令逐条用法见第 11 节，内置命令操作示例见第 12 节。

先 `:pwd` 确认项目根目录；当前开启 autochdir，若文件切换会改变目录，可临时 `:set noautochdir` 后 `:cd 项目目录`。按 `ct` 生成项目 tags，随后 Ctrl+] 跳转定义，Ctrl+T 返回。标签索引不会随每次修改自动重新生成。

`tl` 打开 TagList，Enter 跳转，u 更新，s 切换排序，+/- 展开/折叠，q 关闭。命令包括 `:TlistOpen`、`:TlistClose`、`:TlistUpdate`、`:TlistSync`、`:TlistShowPrototype`、`:TlistShowTag`、`:TlistAddFiles 文件`、`:TlistAddFilesRecursive 目录`、`:TlistSessionSave 文件`、`:TlistSessionLoad 文件`。TagList 的当前文件列表与磁盘 tags 是两个用途，后者主要服务跨文件跳转。

当前符号窗口在右侧、宽 30、按名称排序、仅显示一个文件。完整参数用 `:help taglist.txt`。

### BufExplorer 与 WinManager

`:BufExplorer` 或 `\be` 打开缓冲区列表；Enter 进入文件，s 排序，r 反转排序，u 切换未列出缓冲区，p 切换路径显示，F1 帮助，q 退出。d 删除缓冲区，D 清除缓冲区记录，不是删除磁盘文件；未保存文件需要先处理。

`\bs`/`:BufExplorerHorizontalSplit` 水平打开，`\bv`/`:BufExplorerVerticalSplit` 垂直打开。WinManager 用 `wm`，当前布局为 `FileExplorer,BufExplorer`、宽 25；`:WManager` 打开、`:WMClose` 关闭。侧栏中按 ? 或插件帮助查看窗口专用快捷键。

### Tabular 与 EasyAlign

选择若干行后输入 `:Tabularize /=` 按等号对齐；不选择时命令会按插件规则寻找当前连续区域。要限定全文件，显式用 `:%Tabularize /=`。

例如 `a=1;` 与 `long_name=2;` 会把等号排在同一列。当前预设：`,.` 对齐 `<=`，`,,` 逗号，`,=` 等号，`,:` 冒号，`,;` 分号，`,c` 双斜杠，`,a` assign，`,w` wire，`,r` reg，`,I` In，`,O` Out；`,{` 依次对齐左右花括号，`,[` 对齐方括号，`,(` 对齐圆括号，`,i` 对齐 input/逗号/注释，`,o` 对齐 output/逗号/注释，`,s` 对齐位宽中的方括号/冒号及标点。其他符号预设见快捷键附件，正则特殊符号须按语法转义。

`:1,10EasyAlign =` 对第 1–10 行按等号对齐，`:LiveEasyAlign` 提供实时交互。可自定义映射到 `<Plug>(EasyAlign)`，见定制示例。`:help Tabular.txt`；EasyAlign 完整行为可阅读 `user\autoload\easy_align.vim`，当前补齐的是入口与主体，没有安装其帮助文档。

### NERDCommenter

普通模式 Backspace 注释/取消当前行；多行选择后用 `\c` 后 Space 切换注释（Backspace 当前只配置了普通模式）。`\cc` 注释，`\cu` 取消，`\ci` 逐行反转，`\cs` 装饰块注释，`\cy` 先复制再注释，`\c$` 注释至行末，`\cA` 行末追加注释，`\cl` 左对齐，`\cb` 双侧对齐，`\ca` 切换注释符。完整选项用 `:help NERDCommenterContents`。

### 缩进、括号与补全

`.ig` 切换引导线，`:IndentGuidesEnable`/`:IndentGuidesDisable` 明确启停；当前线宽为 1。`,ch` 设置当前列辅助线，`:set colorcolumn=80,100` 设置固定列。`:RainbowToggle` 当前缓冲区切换括号着色，`:RainbowLoad` 重新加载。

AutoComplPop 输入过程中自动触发词补全；Ctrl+N/P 选候选，Ctrl+Y 接受，Ctrl+E 取消。`:AcpDisable`/`:AcpEnable` 关闭/打开，`:AcpLock`/`:AcpUnlock` 临时锁定/解锁。它不是语言服务器，不自动提供完整的语义诊断和现代 IDE 功能。

### Vundle

`:PluginList` 查看声明列表，`:PluginDocs` 生成帮助标签，`:PluginInstall` 安装声明的插件，`:PluginUpdate` 更新，`:PluginClean` 清理未声明目录。旧 `Bundle*`、`Vundle*` 名称是别名，全部见命令清单。

当前保留了一些历史镜像名，联网安装/更新不保证仍能正确解析；本次迁移没有验证这些远程来源。新增插件优先明确其官方仓库和依赖；不要把正常运行的本地迁移副本直接批量更新或清理。Git 可用性应在真实 Vim 内用 `:echo executable('git')` 确认，测试环境中可用的 Git 不保证桌面启动时 PATH 相同。

## 6. Verilog 专项

### vlog_inst_gen：从模块生成实例

打开模块源文件，确保包含完整 module/端口声明，按 `,ig`。输出实例复制到剪贴板及默认寄存器，在目标文件按 p 粘贴。`,im` 切换模式：0 复制并在命令行显示，1 仅复制，2 复制并在分屏显示，3 复制并更新文件中的实例注释。默认模式是 0，可改 `g:vlog_inst_gen_mode`。支持部分参数与条件编译写法，但旧解析器不保证覆盖所有 SystemVerilog 语法。

辅助入口 `,,,` 清空输出并把命令行高度改为 1，`,tc` 切换输出颜色；`,zz` 是原作者附带的文本输出功能，源码入口在附录中，与代码生成无关。

### automatic-for-Verilog

打开 `.v` 或执行 `:set ft=verilog` 后加载。Shift+F1 调用 AutoArg（自动端口参数），Shift+F2 调用 AutoDef（自动信号定义），Shift+F3 调用 AutoInst(0)（自动实例端口）。Ctrl+J 查看实例信息，Ctrl+K 跳转实例定义，`:RtlTree` 查看层次树。F8 调用 Draw 菜单的 Invert；`cl`/`cm` 调用两种自动注释操作。

该插件要求相应的自动生成标记及可解析的模块/实例结构。仅有快捷键不表示任意文件都能正确生成，先在工程副本上使用。菜单 Verilog 提供 AutoArg/AutoDef/AutoInst、AutoInst-all、KillAutoArg/KillAutoDef/KillAutoInst 及模板入口；完整菜单及函数见源码索引。删除自动生成区域前保存或备份。SystemVerilog 文件不会因 `.sv` 自动加载这份 verilog ftplugin；如需复用应按下面方法增加兼容入口并测试语法。

典型标记为模块端口中的 `/*autoarg*/`、实例端口中的 `/*autoinst*/`、独立行 `/*autodef*/`。AutoArg 主要扫描独立 input/output/inout 声明，不能假定 ANSI 风格端口也完全适配。实例定义查找还依赖工程文件可被插件找到；结果不完整时先核实源文件和标记。

| 附加菜单/函数 | 用途与操作 |
|---|---|
| Draw.AddClk / `:call AddClk()` | 在注释中插入时钟波形示意 |
| Draw.AddSig / `:call AddSig()` | 添加默认 sig 文本波形示意；生成后手动修改名称和波形 |
| Draw.AddBus / `:call AddBus()` | 添加总线示意 |
| Draw.AddBlk / `:call AddBlk()` | 添加空白绘图区 |
| `:call AddNeg()` | 在适用的信号行标记 neg；并非逻辑综合运算 |
| Draw.Invert / F8 | 在插件的绘图区进行反转操作 |
| Always 菜单 | 插入组合、正边沿、负边沿及双边沿 always 模板；函数 AlB/AlBp/AlBn/AlBpn/AlBnn |
| Verilog.Header / `:call AddHeader()` | 插入该插件自身模板，与配置中的 header 缩写不同 |
| `:call ShowCall()` | RTL 树场景返回上一层调用 |
| `:call KillAuto()` | 删除插件的自动生成内容，执行前保存备份 |

工具栏自定义图标引用 `$HOME/.vim/after/*.xpm`，旧来源未包含这些图标；菜单及函数可用，不能把工具栏图标显示视为已验证。绘图、RTL 层次及各种自动生成模板是源码确认的能力，本次 29 项迁移测试没有逐一验证它们在实际工程中的输出。

**冲突：**插件使用全局 `map`，首次加载后 F8、cl、cm、Ctrl+J/K 等映射可能影响其他文件。F8 的顺序为原 GDB → WinManager → Verilog Invert。Vim 原生 `cl` 是修改一个字符，`cm` 中的 c 是修改操作符，现在会被插件映射截获。不要依据旧快捷键描述假定仍是原生行为，用 `:verbose nmap cl` 确认。

## 7. 编译与调试现状

F5 调用 `CompileRunGcc()`：C/C++ 执行 g++ 后运行输出；Java 执行 javac/java；shell 运行脚本。`:call Rungdb()` 执行 g++ -g 后启动 gdb。C/C++ 的 `\`+Space 执行 make，当前 makeprg 为 `g++ -Wall %`。

这些是历史简易函数，存在 Unix 风格 `./` 执行写法、未充分处理含空格路径和失败退出的局限；不能将它们等同于已适配的 Windows 构建系统。本次只保留配置，未验证编译/调试端到端。使用前在 Vim 中检查 `:echo executable('g++')`、gdb/javac/java/bash，并按工程需要设置 `makeprg` 或替换函数。安装目录里的工具路径与工程里的相对路径是不同概念。

## 8. 根据需要定制

### 配置位置和生效规则

主配置是 `C:\vim_packet\Vim\vim92\user\vimrc`。入口 `C:\vim_packet\Vim\_vimrc` 只负责加载它。用 `:e $VIMRUNTIME/user/vimrc` 打开主配置；修改前备份。修改简单 `set` 可立即在命令行测试，确认后保存到配置，重新启动验证。不要反复 source 整个历史配置，它有未分组/未清理的 autocmd 和部分不带 `!` 的函数，重复加载可能重复执行或报错。

设置覆盖写在配置末尾；插件启动时设置或映射可能再覆盖它。需要最终覆盖的映射可放在 `user\after\plugin\personal.vim`；文件类型设置放在 `user\after\ftplugin\verilog.vim`。创建目录后不要直接改 Vim 自带 `syntax`、`ftplugin` 或 exe/DLL。

### 常用外观、缩进、编码修改

```vim
" 放在 user/vimrc 末尾；示例按需选择，不要求全部启用。
set guifont=Consolas:h12
colorscheme desert
set lines=40 columns=140
set number relativenumber
set tabstop=4 softtabstop=4 shiftwidth=4 expandtab
set wrap
set ignorecase smartcase
set nogdefault
set noautochdir
set colorcolumn=100
set undofile
set swapfile
```

`set` 修改默认及当前选项，`setlocal` 只改当前缓冲区/窗口。例如 Verilog 用 4 空格、其他语言用 2，可放入 after/ftplugin：`setlocal tabstop=4 softtabstop=4 shiftwidth=4 expandtab`。新文件保持 UTF-8；读取乱码时可 `:e ++enc=cp936` 重读，写出前确认内容，再 `:setlocal fileencoding=utf-8` 和 `:w`。重读可能丢弃未保存修改，先保存副本。

### 修改快捷键与解决冲突

```vim
" user/after/plugin/personal.vim，示例：分离三个 F8 功能。
nnoremap <silent> <F8> :WMToggle<CR>
nnoremap <silent> <F9> :call Rungdb()<CR>
nnoremap <silent> <leader>vi :VlogInstGen<CR>
xmap <BS> <Plug>NERDCommenterToggle
```

Verilog ftplugin 加载较晚，仍可能覆盖全局 F8。要完整修正，应在用户插件 `bundle\automatic-for-Verilog\ftplugin\verilog.vim` 中把 `map <F8>` 改为 `nnoremap <buffer> <F10>`，并把 cl/cm 改成不冲突的缓冲区快捷键，如 `<leader>vl`/`<leader>vm`；Ctrl+J/K 等也可改成 `<buffer>`。这是对迁移插件副本的修改，后续更新插件可能覆盖，需记录补丁。已加载的旧全局映射需重启才能彻底清除。

推荐非递归 `nnoremap`、`inoremap`、`xnoremap`；插件 `<Plug>` 入口通常用 `nmap`/`xmap` 以允许递归。按当前模式分别定义，不要随意使用覆盖多模式的 `map`。

```vim
" 使用 EasyAlign：选择行后按 ga，再按 =。
xmap ga <Plug>(EasyAlign)
nmap ga <Plug>(EasyAlign)
" 普通 Ctrl+S 只保存，不进入插入模式。
nnoremap <C-S> :w<CR>
```

Leader 若改成逗号，需要在所有使用 Leader 的插件/映射之前设 `let mapleader=','`，并重新评估现有大量逗号映射；改完重启。查看来源用 `:verbose nmap <F8>`、`:verbose imap begin`；删除某模式映射用 `:nunmap 键`，不要把不存在映射的报错当作插件故障。

### 修改模板和自动操作

新文件作者、邮箱等在 `SetTitle()` 中；修改字符串即可。Verilog header 位于 `ab header ...`，可以替换公司、作者、版本、日期和模块名。当前固定日期不会自动更新；可以改为单独函数生成模板，减少长缩写中的退格操作。取消 begin 自动展开用 `iunmap begin`（放 after/plugin），取消 header 用 `iunabbrev header`。

增加自己的自动操作使用具名组，避免重复注册：

```vim
augroup PersonalSettings
  autocmd!
  autocmd FileType verilog,systemverilog setlocal shiftwidth=4 softtabstop=4 expandtab
augroup END
```

这段 `autocmd!` 只清除该组；不要在无组环境执行清除所有 autocmd 的命令。系统识别错误时先 `:verbose set filetype?`，不要用无差别 `set ft=...` 改全部文件。

### 修改插件选项

| 需要 | 可修改的设置 |
|---|---|
| TagList 宽度/位置/排序 | `let g:Tlist_WinWidth=40`、`let g:Tlist_Use_Right_Window=0`、`let g:Tlist_Sort_Type='order'` |
| WinManager 布局 | `let g:winManagerWidth=30`；`let g:winManagerWindowLayout='FileExplorer,TagList'` |
| 文件树宽度/显示行号 | `let g:NERDTreeWinSize=35`、`let g:NERDTreeShowLineNumbers=1` |
| 注释符后空格 | `let g:NERDSpaceDelims=1`；设 0 取消 |
| 缩进线宽度/启动启用 | `let g:indent_guides_guide_size=1`、`let g:indent_guides_enable_on_vim_startup=1` |
| 彩色括号启动启用 | `let g:rainbow_active=1`，须放在 rainbow 插件加载之前 |
| 实例输出方式 | `let g:vlog_inst_gen_mode=1` 会被插件内部默认赋值覆盖；应修改迁移插件的默认值或在 after/plugin 中设置 |
| tags 搜索父目录 | `set tags=./tags;,tags`；先确认项目边界和 autochdir 行为 |

设置插件选项前查对应本地帮助或源码默认值。某些变量在加载时读取，修改后应重启；不要修改名称看似相关但没有实际使用的变量，例如 `Tlist_Show_men` 和 `miniBufExpl*`。

### 新增/停用组件和扩展 SystemVerilog

Vundle 管理的组件通过 `Bundle` 声明，停用可注释相应声明并重启；先保留目录，不需要立刻删除。直接放在 `user\plugin` 的组件自动加载，停用可把文件改为非 `.vim` 扩展名，并确认依赖。新插件可以放在自有 runtime 或包目录，先阅读其说明，明确加载顺序与依赖。

要让旧 Verilog 自动化插件对 SystemVerilog 也加载，可新建 `user\after\ftplugin\systemverilog.vim`：

```vim
execute 'source ' . fnameescape(g:migration_user . '/bundle/automatic-for-Verilog/ftplugin/verilog.vim')
```

这只是加载入口，不会扩大旧解析器的语法支持；类、接口、复杂参数等需要专门测试。原插件的全局加载保护也使它只初始化一次。

## 9. 自查与验证

修改后重启并检查：`:messages` 有无错误，`:scriptnames` 是否加载预期脚本，`:verbose set 选项?` 和 `:verbose map 键` 查看来源。在临时文件中实际执行操作，比只查看命令存在更可靠。

迁移验证脚本可在 PowerShell 执行：

```powershell
& 'C:\vim_packet\Vim\vim92\vim.exe' -N -u 'C:\vim_packet\Vim\_vimrc' -i NONE -n -es -S 'C:\Users\13269\Documents\ChatGPT\vim-verilog\migration\verify.vim'
```

结果在 `migration\results.txt`。该脚本验证 29 项迁移能力，不覆盖全部 Vim 命令，也不覆盖所有 Verilog 工程语法、GUI 交互或外部编译器。手册清单更新脚本是 `migration\inventory.vim`，以相同方式替换 `-S` 参数运行即可。

需要完整解释某个内置参数时，优先使用本机 `:help`；这份手册给任务入口、实际定制点和完整索引，不把成千上万的帮助条目伪装成一个固定“功能总数”。

## 10. `:!ctags -R` 完整使用教程

### 10.1 它属于什么组件

属于 **Universal Ctags 外部工具**，不是 TagList 命令。`:!` 是 Vim 执行外部程序的入口，`ctags` 是程序名，`-R` 等价于 `--recurse`，表示递归扫描目录。完整命令扫描当前工作目录及子目录的可识别源文件，生成磁盘上的 `tags` 索引；默认重写原 tags，不修改被扫描的源代码。

Ctags 生成符号的位置索引，Vim 利用 tags 跳转，TagList 另外调用 Ctags 展示符号窗口。索引不是编译结果，也不是仿真、语法检查或逻辑正确性验证。Verilog 的宏和复杂条件编译可能影响定位；旧插件和 Ctags 的语法支持也不完全相同。

### 10.2 一次完整操作

假定工程是 `D:/Projects/rtl_demo`，里面有 `rtl/top.v` 和 `rtl/fifo.v`。请把示例路径换成真实工程。

```vim
" 1. 确认工具可见；应返回 1。
:echo executable('ctags')
" 2. 确认实际找到的是哪个程序。
:echo exepath('ctags')
" 3. 保存源文件；索引读取磁盘文件，不读取未保存缓冲区。
:wall
" 4. 固定当前工程目录，避免打开其他文件后目录变化。
:set noautochdir
:cd D:/Projects/rtl_demo
:pwd
" 5. 创建索引；完成后某些界面需要回车返回。
:!ctags -R
" 6. 当前文件在子目录时也向上查找 tags。
:set tags=./tags;,tags
" 7. 验证文件与跳转。
:echo filereadable('tags')
:tag fifo
```

步骤 7 的文件检查是在工程根目录执行，应返回 1。`:tag fifo` 要求工程确有名为 fifo 的标签。光标放到 fifo 名字上按 Ctrl+] 也可跳转，Ctrl+T 返回；同名模块用 `:tselect fifo` 选择，`:tags` 查看标签跳转栈。注意 `:tags` 并不列出磁盘 tags 的所有符号。

普通模式快捷键 `ct` 已配置为使用 `g:Tlist_Ctags_Cmd` 的明确路径执行 `-R`，比依赖 PATH 更容易定位正确版本。

### 10.3 常用变体及每个参数

| 命令 | 用法与结果 |
|---|---|
| `:!ctags --version` | 显示工具版本，当前应为 Universal Ctags 6.1.0 |
| `:!ctags --help` | 查看当前版本完整参数 |
| `:!ctags -R` | 当前目录递归建索引，输出当前目录的 tags |
| `:!ctags -R rtl` | 只递归扫描 rtl 子目录，tags 仍默认输出到当前目录 |
| `:!ctags -R rtl tb` | 扫描 rtl 和 tb 两个目录 |
| `:!ctags -R --languages=Verilog,SystemVerilog` | 仅扫描映射到这两种语言的文件 |
| `:!ctags -R --exclude=.git --exclude=build --exclude=sim` | 排除版本控制、构建和仿真输出目录；可重复指定排除项 |
| `:!ctags -R -f rtl.tags rtl` | `-f` 指定输出文件名；随后 `:set tags=./rtl.tags;` 使用它 |
| `:!ctags -f - rtl/fifo.v` | 只扫描一个文件，把标签输出到屏幕；`-f -` 不生成磁盘 tags |
| `:!ctags -a rtl/new_module.v` | `-a` 把标签追加到现有 tags；不删除过期定义，可能产生重复，日常更新优先重建 |
| `:!ctags --list-languages` | 查看支持的语言；列表不等于每种语言都能完整语义解析 |
| `:!ctags --list-kinds=Verilog` | 查看 Verilog 标签种类 |

Windows 含空格路径必须使用双引号，例如 `:cd D:/Projects/My RTL` 的文件名输入可用 Tab 补全；外部命令明确写 `:!ctags -R "D:/Projects/My RTL/rtl"`。指定绝对扫描目录时，标签文件的相对路径基准容易混淆，日常推荐先 cd 工程根目录，再扫描相对目录。

若 PATH 找不到工具，可使用配置中已确定的路径：

```vim
:execute '!' . shellescape(g:Tlist_Ctags_Cmd) . ' -R'
```

### 10.4 推荐的 RTL 工程命令与定制

```vim
:!ctags -R --languages=Verilog,SystemVerilog --exclude=.git --exclude=build --exclude=sim rtl
```

若想将上述操作固定到快捷键，可以放入 `user/after/plugin/personal.vim`：

```vim
" 先手动 cd 到工程根目录；该快捷键不会替你识别工程根目录。
nnoremap <silent> <leader>tg :execute '!' . shellescape(g:Tlist_Ctags_Cmd) . ' -R --languages=Verilog,SystemVerilog --exclude=.git --exclude=build --exclude=sim rtl'<CR>
set tags=./tags;,tags
```

`\tg` 新快捷键要求工程实际有 rtl 目录。不建议未经测量就在每次保存时递归重建大型工程索引。小项目若需自动更新，可以写限定工程根目录的函数和具名 BufWritePost 组；必须处理保存事件中的工作目录变化、执行失败和运行时间。

### 10.5 常见问题

| 现象 | 检查和处理 |
|---|---|
| 提示不是内部或外部命令 | `:echo executable('ctags')`、`:echo exepath('ctags')`；用明确路径命令或重启已迁移的 Vim |
| 生成 tags 但 Ctrl+] 找不到符号 | `:pwd`、`:set tags?`、`:tselect 名称`；确认扫描范围包含定义、源码已保存 |
| 打开子目录文件后失效 | 设置 `tags=./tags;,tags`，或直接配置工程 tags 的绝对路径 |
| 跳到已删除位置 | 保存文件后重新执行 `ct`，不要持续追加旧标签 |
| 同名模块很多 | `:tselect 模块名`，按文件路径选择；缩小扫描目录和语言范围 |
| 扫描太慢 | 排除 build/sim/IP 生成目录，扫描 rtl 等必要目录 |
| 无法创建 tags | 检查工程目录写权限和输出路径；无需修改 vim81 |
| TagList 可显示但跨文件跳转不行 | 两者用途不同，仍需创建项目 tags 并正确设置 `tags` 选项 |
| 工具调用异常 | `:verbose set shell? shellcmdflag? shellxquote? shellredir?`；迁移配置使用 cmd.exe，不应直接套用 PowerShell 引号规则 |

## 11. 已加载的 119 个用户命令逐条用法

下列命令来自 Verilog 加载后的完整命令清单，包括 Vim 自带脚本的用户命令。表格列出每个名字；别名共享同一说明。`[参数]` 表示可选，`{参数}` 表示必须；它们是说明占位，不要把方括号/花括号一起输入。命令前加 `:数字,数字` 限定行范围，`:%` 表示全文件，`:'<,'>` 表示上次可视选区。示例路径均需替换。

### 11.1 补全、引导线、对齐与实例（18 个）

| 命令 | 所属组件 | 使用方法、参数与结果 |
|---|---|---|
| `AcpEnable` | AutoComplPop 自动补全 | `:AcpEnable`，启用自动补全 |
| `AcpDisable` | AutoComplPop 自动补全 | `:AcpDisable`，停用自动补全 |
| `AcpLock` | AutoComplPop 自动补全 | `:AcpLock`，增加一次锁计数以临时禁止触发；每次需对应一次解锁 |
| `AcpUnlock` | AutoComplPop 自动补全 | `:AcpUnlock`，减少一次锁计数；无锁时调用会抛出 not locked |
| `AutoComplPopEnable` | AutoComplPop 自动补全 | `:AutoComplPopEnable`，AcpEnable 的旧别名 |
| `AutoComplPopDisable` | AutoComplPop 自动补全 | `:AutoComplPopDisable`，AcpDisable 的旧别名 |
| `AutoComplPopLock` | AutoComplPop 自动补全 | `:AutoComplPopLock`，AcpLock 的旧别名 |
| `AutoComplPopUnlock` | AutoComplPop 自动补全 | `:AutoComplPopUnlock`，AcpUnlock 的旧别名，仍要求已有锁计数 |
| `IndentGuidesEnable` | Indent-Guides 缩进引导线 | `:IndentGuidesEnable`，启用缩进线 |
| `IndentGuidesDisable` | Indent-Guides 缩进引导线 | `:IndentGuidesDisable`，停用缩进线 |
| `IndentGuidesToggle` | Indent-Guides 缩进引导线 | `:IndentGuidesToggle`，在启停状态间切换 |
| `Tabularize` | Tabular 对齐插件 | `:1,10Tabularize /=`，按等号对齐指定行；参数也可为保存的模式名 |
| `AddTabularPattern` | Tabular 对齐插件 | `:AddTabularPattern first_comma /^[^,]*\zs,/r0c0l0`，保存命名模式；使用 `:Tabularize first_comma`；`!` 允许覆盖同名项 |
| `AddTabularPipeline` | Tabular 对齐插件 | 创建命名多步对齐流水线，语法 `{名称} {正则} {表达式列表}`，每个表达式操作变量 lines；见下方实例；`!` 覆盖同名项 |
| `EasyAlign` | EasyAlign 对齐插件 | `:1,10EasyAlign =`，指定行按等号对齐；省略参数进入交互选择分隔符；`!` 切换对齐方向行为，详细规则按插件版本 |
| `LiveEasyAlign` | EasyAlign 对齐插件 | `:1,10LiveEasyAlign`，对范围进行实时交互对齐；按提示选分隔符，退出后核实结果 |
| `VlogInstGen` | vlog_inst_gen 实例生成插件 | `:VlogInstGen`，解析当前模块并生成实例；无参数 |
| `VlogInstMod` | vlog_inst_gen 实例生成插件 | `:VlogInstMod`，轮换实例输出模式；无参数 |

流水线语法不等于多条 Ex 命令串联。下面的具体表达式沿用 Tabular 的 API，先在临时文件执行：

```vim
:AddTabularPipeline eq_pipe /=/ map(a:lines, 'substitute(v:val, "\\s*$", "", "")') | tabular#TabularizeStrings(a:lines, "=", "l1")
:1,10Tabularize eq_pipe
```

配置长期保存这些声明时放在 after/plugin，确保 Tabular 先加载；用 `:help tabular-scripting` 或本地 Tabular.txt 核对表达式要求。

### 11.2 标签、缓冲区、窗口与括号（33 个）

| 命令 | 所属组件 | 使用方法、参数与结果 |
|---|---|---|
| `Tlist` | TagList 符号侧栏（调用 Ctags） | `:Tlist`，TlistToggle 别名 |
| `TlistToggle` | TagList 符号侧栏（调用 Ctags） | `:TlistToggle`，打开/关闭符号窗口 |
| `TlistOpen` | TagList 符号侧栏（调用 Ctags） | `:TlistOpen`，明确打开 |
| `TlistClose` | TagList 符号侧栏（调用 Ctags） | `:TlistClose`，明确关闭 |
| `TlistUpdate` | TagList 符号侧栏（调用 Ctags） | `:TlistUpdate`，重新解析当前文件 |
| `TlistAddFiles` | TagList 符号侧栏（调用 Ctags） | `:TlistAddFiles rtl/top.v rtl/fifo.v`，把文件加入符号列表 |
| `TlistAddFilesRecursive` | TagList 符号侧栏（调用 Ctags） | `:TlistAddFilesRecursive rtl`，递归加入目录文件；可用插件支持的筛选参数，见帮助 |
| `TlistHighlightTag` | TagList 符号侧栏（调用 Ctags） | `:TlistHighlightTag`，高亮当前光标所在符号 |
| `TlistSync` | TagList 符号侧栏（调用 Ctags） | `:TlistSync`，TlistHighlightTag 别名 |
| `TlistLock` | TagList 符号侧栏（调用 Ctags） | `:TlistLock`，暂停列表自动更新 |
| `TlistUnlock` | TagList 符号侧栏（调用 Ctags） | `:TlistUnlock`，恢复自动更新 |
| `TlistSessionSave` | TagList 符号侧栏（调用 Ctags） | `:TlistSessionSave taglist.session`，保存符号列表会话，不保存代码内容 |
| `TlistSessionLoad` | TagList 符号侧栏（调用 Ctags） | `:TlistSessionLoad taglist.session`，加载已保存会话 |
| `TlistShowTag` | TagList 符号侧栏（调用 Ctags） | `:TlistShowTag` 显示当前标签；`:TlistShowTag rtl/top.v 100` 查询指定文件第 100 行附近标签，文件需已被处理 |
| `TlistShowPrototype` | TagList 符号侧栏（调用 Ctags） | `:TlistShowPrototype` 显示当前标签原型；也接受文件和行号，如 `:TlistShowPrototype main.c 50` |
| `TlistDebug` | TagList 符号侧栏（调用 Ctags） | `:TlistDebug [日志文件]`，启用调试日志；无文件时存入插件内存 |
| `TlistMessages` | TagList 符号侧栏（调用 Ctags） | `:TlistMessages`，显示调试记录 |
| `TlistUndebug` | TagList 符号侧栏（调用 Ctags） | `:TlistUndebug`，关闭调试 |
| `BufExplorer` | BufExplorer 缓冲区管理 | `:BufExplorer`，当前窗口显示缓冲区列表 |
| `BufExplorerHorizontalSplit` | BufExplorer 缓冲区管理 | `:BufExplorerHorizontalSplit`，水平分屏显示列表 |
| `BufExplorerVerticalSplit` | BufExplorer 缓冲区管理 | `:BufExplorerVerticalSplit`，垂直分屏显示列表 |
| `WMToggle` | WinManager 窗口管理 | `:WMToggle`，打开/关闭组合侧栏 |
| `WManager` | WinManager 窗口管理 | `:WManager`，打开组合侧栏 |
| `WMClose` | WinManager 窗口管理 | `:WMClose`，关闭组合侧栏 |
| `FirstExplorerWindow` | WinManager 窗口管理 | `:FirstExplorerWindow`，焦点移到第一个浏览器窗口；需侧栏已打开 |
| `BottomExplorerWindow` | WinManager 窗口管理 | `:BottomExplorerWindow`，焦点移到最后一个浏览器窗口 |
| `WinManagerGotoNextInGroup` | WinManager 窗口管理 | `:WinManagerGotoNextInGroup 'FileExplorer'`，按浏览器名称切换组内下一个浏览器，名称必须加单引号，供高级布局使用 |
| `WinManagerGotoPrevInGroup` | WinManager 窗口管理 | `:WinManagerGotoPrevInGroup 'FileExplorer'`，原意为同组反向切换；旧源码的可选参数判断疑似错误，可能仍向前，未验证 |
| `SVarValueWinManager` | WinManager 窗口管理 | `:SVarValueWinManager 'MRUList'`，查看指定 WinManager 内部变量，非日常操作 |
| `RainbowLoad` | rainbow 彩色括号插件 | `:RainbowLoad`，加载当前缓冲区彩色括号规则 |
| `RainbowToggle` | rainbow 彩色括号插件 | `:RainbowToggle`，切换当前缓冲区着色 |
| `RtlTree` | automatic-for-Verilog 自动化插件 | `:RtlTree`，打开/关闭旧 Verilog 插件层次树；需要工程模块可被查找 |
| `DiffOrig` | Vim 自带示例配置（调用内置 diff） | `:DiffOrig`，把当前未保存缓冲区与磁盘原文件对比；原文件不被写入 |

### 11.3 NERDTree（12 个）

| 命令 | 所属组件 | 使用方法、参数与结果 |
|---|---|---|
| `NERDTree` | NERDTree 文件树插件 | `:NERDTree [目录]`，在当前标签页创建树；例如 `:NERDTree D:/Projects/rtl_demo` |
| `NERDTreeToggle` | NERDTree 文件树插件 | `:NERDTreeToggle [目录]`，切换树显示 |
| `NERDTreeClose` | NERDTree 文件树插件 | `:NERDTreeClose`，关闭当前标签页树 |
| `NERDTreeFocus` | NERDTree 文件树插件 | `:NERDTreeFocus`，焦点移至树，必要时创建 |
| `NERDTreeFind` | NERDTree 文件树插件 | `:NERDTreeFind [文件]`，定位指定文件；无参数定位当前文件 |
| `NERDTreeCWD` | NERDTree 文件树插件 | `:NERDTreeCWD`，以当前工作目录建立/调整树 |
| `NERDTreeFromBookmark` | NERDTree 文件树插件 | `:NERDTreeFromBookmark 工程名`，打开已保存书签对应目录；书签必须存在 |
| `NERDTreeMirror` | NERDTree 文件树插件 | `:NERDTreeMirror`，在当前标签页镜像已有树 |
| `NERDTreeRefreshRoot` | NERDTree 文件树插件 | `:NERDTreeRefreshRoot`，重新读取根目录 |
| `NERDTreeVCS` | NERDTree 文件树插件 | `:NERDTreeVCS [目录]`，向父目录寻找 .git/.svn/.hg 等标记，以版本库根目录打开文件树；不是显示 Git 状态的插件，未验证 |
| `NERDTreeToggleVCS` | NERDTree 文件树插件 | `:NERDTreeToggleVCS [目录]`，切换以上以版本库根目录为根的树，未验证 |
| `NoMatchParen` | Vim 自带 matchparen 括号高亮 | `:NoMatchParen`，关闭 Vim 内置的光标附近配对括号高亮；与 Rainbow 独立 |

树窗口打开后还会注册缓冲区专用命令：`:Bookmark 名称` 保存当前节点书签、`:BookmarkToRoot 名称` 以书签为根、`:RevealBookmark 名称` 定位书签、`:OpenBookmark 名称` 打开书签、`:ClearBookmarks [名称...]` 删除指定/当前节点书签、`:ClearAllBookmarks` 删除所有书签、`:ReadBookmarks` 重读书签、`:WriteBookmarks` 保存书签、`:EditBookmarks` 编辑书签文件。它们不在启动时的 119 命令统计内；具体可用项以树窗口内 `:command` 为准。

### 11.4 插件管理及所有别名（21 个）

| 命令 | 所属组件 | 使用方法、参数与结果 |
|---|---|---|
| `Plugin` | Vundle 插件管理（联网操作需 Git） | 配置中写 `Plugin '作者/仓库'` 声明插件；要在 Vundle 初始化之后 |
| `Bundle` | Vundle 插件管理（联网操作需 Git） | `Bundle '作者/仓库'`，Plugin 的旧声明入口 |
| `PluginInstall` | Vundle 插件管理（联网操作需 Git） | `:PluginInstall [插件名]`，安装全部/指定声明；`!` 执行更新路径 |
| `BundleInstall` | Vundle 插件管理（联网操作需 Git） | `:BundleInstall [插件名]`，同 PluginInstall；支持 `!` |
| `VundleInstall` | Vundle 插件管理（联网操作需 Git） | `:VundleInstall [插件名]`，同 PluginInstall；支持 `!` |
| `PluginUpdate` | Vundle 插件管理（联网操作需 Git） | `:PluginUpdate`，等价于 PluginInstall!，联网更新 |
| `BundleUpdate` | Vundle 插件管理（联网操作需 Git） | `:BundleUpdate`，同 PluginUpdate |
| `VundleUpdate` | Vundle 插件管理（联网操作需 Git） | `:VundleUpdate`，同 PluginUpdate |
| `PluginList` | Vundle 插件管理（联网操作需 Git） | `:PluginList`，列出声明插件；`!` 列表行为按旧版本实现 |
| `BundleList` | Vundle 插件管理（联网操作需 Git） | `:BundleList`，同 PluginList；支持 `!` |
| `PluginSearch` | Vundle 插件管理（联网操作需 Git） | `:PluginSearch [关键词]`，搜索旧脚本源；`!` 强制刷新索引；源可能失效 |
| `BundleSearch` | Vundle 插件管理（联网操作需 Git） | `:BundleSearch [关键词]`，同 PluginSearch |
| `VundleSearch` | Vundle 插件管理（联网操作需 Git） | `:VundleSearch [关键词]`，同 PluginSearch |
| `PluginClean` | Vundle 插件管理（联网操作需 Git） | `:PluginClean`，检查并提示清理未声明插件；`:PluginClean!` 跳过交互，会删除目录，先备份 |
| `BundleClean` | Vundle 插件管理（联网操作需 Git） | `:BundleClean`，同 PluginClean；`!` 同样有删除风险 |
| `VundleClean` | Vundle 插件管理（联网操作需 Git） | `:VundleClean`，同 PluginClean；`!` 同样有删除风险 |
| `PluginDocs` | Vundle 插件管理（联网操作需 Git） | `:PluginDocs`，生成声明插件的帮助标签 |
| `BundleDocs` | Vundle 插件管理（联网操作需 Git） | `:BundleDocs`，同 PluginDocs |
| `VundleDocs` | Vundle 插件管理（联网操作需 Git） | `:VundleDocs`，同 PluginDocs |
| `GetLatestVimScripts` | Vim 自带 getscript 脚本更新器 | `:GetLatestVimScripts`，Vim 自带旧脚本下载器，根据 GetLatestVimScripts 数据记录查更新，不是 Vundle |
| `GetScripts` | Vim 自带 getscript 脚本更新器 | `:GetScripts`，同 GetLatestVimScripts |

另一个别名 `:GLVS` 也执行 GetLatestVimScripts（计入下一组）。历史镜像源与本地修改存在兼容风险，本手册描述用途不表示已验证联网操作。

### 11.5 netrw 本地/远程文件浏览（16 个）

| 命令 | 所属组件 | 使用方法、参数与结果 |
|---|---|---|
| `Explore` | Vim 自带 netrw（远程访问需传输工具） | `:Explore [目录]`，当前窗口浏览目录，必要时按插件规则分屏 |
| `Sexplore` | Vim 自带 netrw（远程访问需传输工具） | `:Sexplore [目录]`，水平分屏浏览；`!` 改变分屏方向行为 |
| `Hexplore` | Vim 自带 netrw（远程访问需传输工具） | `:Hexplore [目录]`，水平布局的目录浏览变体；分屏位置见 `:help :Hexplore` |
| `Vexplore` | Vim 自带 netrw（远程访问需传输工具） | `:Vexplore [目录]`，垂直分屏浏览 |
| `Texplore` | Vim 自带 netrw（远程访问需传输工具） | `:Texplore [目录]`，新标签页浏览 |
| `Lexplore` | Vim 自带 netrw（远程访问需传输工具） | `:Lexplore [目录]`，左侧目录侧栏，`!` 使用右侧 |
| `Nexplore` | Vim 自带 netrw（远程访问需传输工具） | `:Nexplore`，向下一匹配文件导航，用于 Explore 的搜索匹配结果 |
| `Pexplore` | Vim 自带 netrw（远程访问需传输工具） | `:Pexplore`，向上一匹配文件导航 |
| `Ntree` | Vim 自带 netrw（远程访问需传输工具） | `:Ntree [目录]`，设置 netrw 树状列表顶层目录，需 netrw 场景 |
| `Nread` | Vim 自带 netrw（远程访问需传输工具） | `:Nread scp://用户@主机/路径/file.v`，读远程文件，依赖 scp 等传输工具；也可用 `:e URL` |
| `Nwrite` | Vim 自带 netrw（远程访问需传输工具） | `:Nwrite scp://用户@主机/路径/file.v`，把当前缓冲区写到远程位置；明确目标后使用 |
| `Nsource` | Vim 自带 netrw（远程访问需传输工具） | `:Nsource URL`，下载并执行远程 Vim 脚本；仅对可信且已审阅脚本使用 |
| `NetUserPass` | Vim 自带 netrw（远程访问需传输工具） | `:NetUserPass` 按插件交互维护连接凭据；支持用户名/密码参数但不建议把密码直接打入可留历史的命令行 |
| `GLVS` | Vim 自带 getscript 脚本更新器 | `:GLVS`，旧脚本更新器别名，见上一组 |
| `DoMatchParen` | Vim 自带 matchparen 括号高亮 | `:DoMatchParen`，重新启用内置匹配括号高亮 |
| `MatchDebug` | Vim 自带 matchit 结构匹配 | `:MatchDebug`，诊断 matchit 的成对结构匹配，通常先设置相应文件类型 |

netrw 远程示例仅说明语法，实际可用性取决于主机、权限和传输工具。不能把未配置的远程连接视为已迁移验证的功能。

### 11.6 逻辑搜索、外部打开、帮助和打包（19 个）

| 命令 | 所属组件 | 使用方法、参数与结果 |
|---|---|---|
| `LogiPat` | Vim 自带 LogiPat 逻辑搜索 | `:LogiPat "clk"&!"reset"`，搜索包含 clk 且不含 reset 的行；引号内为正则，支持 !、&、或运算及括号 |
| `LP` | Vim 自带 LogiPat 逻辑搜索 | `:LP "clk"&"enable"`，LogiPat 别名 |
| `LPR` | Vim 自带 LogiPat 逻辑搜索 | `:LPR "clk"`，旧接口传入额外 r 参数，但本机实现未读取该位置，不能当作可靠的反向搜索；反向用 LogiPatFlags b |
| `LPE` | Vim 自带 LogiPat 逻辑搜索 | `:LPE "clk"&!"reset"`，显示转换后的 Vim 正则，不直接搜索 |
| `LogiPatFlags` | Vim 自带 LogiPat 逻辑搜索 | `:LogiPatFlags b`，设置 search() 标志，例如 b 反向；完整参数见 `:help search()` |
| `LPF` | Vim 自带 LogiPat 逻辑搜索 | `:LPF b`，同 LogiPatFlags；需要至少一个参数 |
| `Launch` | Vim 自带 openPlugin + Windows 启动程序 | `:Launch notepad.exe`，用系统方式启动一个程序，必需一个参数；依赖程序存在 |
| `Open` | Vim 自带 openPlugin + Windows 文件关联 | `:Open 文件路径`，使用系统关联应用打开文件/URL；不是在 Vim 内编辑，文件名含空格应正确转义 |
| `URLOpen` | Vim 自带 openPlugin + Windows URL 关联 | `:URLOpen https://example.com`，使用系统关联打开 URL，不进行文件补全 |
| `Tutor` | Vim 自带 tutor 教程 | `:Tutor`，打开交互式教程；可选课程名通过 Tab 补全 |
| `MANPAGER` | Vim 自带 manpager（需外部 man） | `:MANPAGER`，把由 man 传入的内容作为帮助页显示；Windows 默认未必有 man 工具 |
| `MatchEnable` | Vim 自带 matchit 结构匹配 | `:MatchEnable`，启用 matchit 扩展的结构配对能力，支持的结构由文件类型决定 |
| `MatchDisable` | Vim 自带 matchit 结构匹配 | `:MatchDisable`，关闭上述扩展 |
| `TOhtml` | Vim 自带 tohtml HTML 导出 | `:%TOhtml`，把整个缓冲区带语法颜色导出为 HTML 缓冲区；用 `:w 文件.html` 保存；也可限定范围 |
| `MkVimball` | Vim 自带 vimball 打包 | 在临时缓冲区逐行列出待打包的相对文件路径，选择这些行后 `:'<,'>MkVimball 包名`，生成 Vimball；`!` 覆盖现有包 |
| `UseVimball` | Vim 自带 vimball 安装 | 打开可信 .vba 文件后 `:UseVimball [目标目录]`，解包安装，会写入文件；可先 VimballList 审阅 |
| `VimballList` | Vim 自带 vimball 列表 | 打开 .vba 后 `:VimballList`，列出内容，不安装 |
| `RmVimball` | Vim 自带 vimball 卸载 | `:RmVimball [包名] [目录]`，按 Vimball 安装记录移除文件，可能删除组件，使用前备份并看 `:help :RmVimball` |
| `Vimuntar` | Vim 自带 tar 插件 + 外部 tar/解压工具 | 打开 tar 归档后 `:Vimuntar [目标目录]`，将当前归档安装/解包到用户运行目录或指定目标；参数是目标目录而非归档名，需要外部 tar/解压工具，会写入文件 |

以上分组共 119 个不同名字。分组数量是便于阅读的组织方式，并不表示所有命令来自该标题中的单一组件。没有对安装、更新、删除、远程写入等命令执行功能测试。

## 12. 内置命令：参数、范围和实际示例

### 12.1 先理解命令语法

`:命令 [参数]` 在命令行执行。`:10,20命令` 针对第 10–20 行；`:%命令` 针对全文件；`:.命令` 针对当前行；`:$命令` 针对最后一行。可视选择后按 : 自动带入范围。`!` 的含义由命令决定，不能一概理解为“强制”：`:q!` 放弃修改，`:w!` 尝试强制写入，`:!程序` 执行外部程序，`:范围!程序` 把选中行交给外部程序过滤并替换。

### 12.2 文件、窗口、目录与状态

| 命令 | 所属组件 | 使用方法 |
|---|---|---|
| `:edit` / `:e` | Vim 内置命令 | `:e rtl/top.v` 打开文件；`:e!` 重读并放弃未保存修改 |
| `:write` / `:w` | Vim 内置命令 | `:w` 保存当前文件；`:w copy.v` 写到另一个路径；`:10,20w slice.v` 保存部分行 |
| `:wall` / `:wa` | Vim 内置命令 | 保存所有修改过且可写的缓冲区，失败项仍需处理 |
| `:saveas` | Vim 内置命令 | `:saveas new_name.v` 另存并切换当前文件名 |
| `:quit` / `:q` | Vim 内置命令 | 关闭当前窗口；`:q!` 放弃该窗口所需的修改检查，其他窗口/缓冲区仍可能存在 |
| `:qall` / `:qa` | Vim 内置命令 | 退出全部窗口；`:qa!` 会丢弃未保存内容 |
| `:wq` / `:x` | Vim 内置命令 | 写入并退出；x 只在需要时写入，wq 明确执行写入 |
| `:read` / `:r` | Vim 内置命令 | `:r template.v` 在当前行下插入文件；`:r !ctags --version` 插入程序输出 |
| `:file` / `:f` | Vim 内置命令 | 显示当前文件信息；`:f 新名` 只改变缓冲区文件名，不立刻移动磁盘文件 |
| `:pwd` | Vim 内置命令 | 显示当前工作目录 |
| `:cd` | Vim 内置命令 | `:cd D:/Projects/rtl_demo` 设置全局工作目录 |
| `:lcd` | Vim 内置命令 | `:lcd 目录` 设置当前窗口的局部目录 |
| `:tcd` | Vim 内置命令 | `:tcd 目录` 设置当前标签页目录 |
| `:ls` / `:buffers` | Vim 内置命令 | 列出缓冲区与状态、编号；不是目录文件列表 |
| `:buffer` / `:b` | Vim 内置命令 | `:b 3` 按编号切换；`:b top` 按匹配名字切换 |
| `:bnext` / `:bn` | Vim 内置命令 | 下一个缓冲区 |
| `:bprevious` / `:bp` | Vim 内置命令 | 上一个缓冲区 |
| `:bdelete` / `:bd` | Vim 内置命令 | `:bd 3` 删除缓冲区，不删除磁盘文件；`!` 可能丢弃修改 |
| `:bwipeout` / `:bw` | Vim 内置命令 | 完全清除缓冲区及相关记录；并非磁盘删除 |
| `:split` / `:sp` | Vim 内置命令 | `:sp file.v` 水平分屏打开文件 |
| `:vsplit` / `:vsp` | Vim 内置命令 | `:vsp file.v` 垂直分屏打开文件 |
| `:close` | Vim 内置命令 | 关闭当前分屏 |
| `:only` | Vim 内置命令 | 仅保留当前窗口，遇到未保存内容需处理 |
| `:resize` | Vim 内置命令 | `:resize 20` 设置窗口高度；`:vertical resize 80` 设置宽度 |
| `:tabnew` | Vim 内置命令 | `:tabnew file.v` 新建标签页 |
| `:tabnext` / `:tabprevious` | Vim 内置命令 | 前后标签页；`:tabnext 2` 切到第二页 |
| `:tabclose` | Vim 内置命令 | 关闭当前标签页 |
| `:args` | Vim 内置命令 | `:args rtl/*.v` 设置文件参数列表 |
| `:next` / `:previous` | Vim 内置命令 | 参数列表前后文件，不同于 bn/bp 的缓冲区列表 |
| `:argdo` | Vim 内置命令 | `:argdo setlocal expandtab` 对参数列表执行命令；若批量修改要明确是否 update 保存 |
| `:bufdo` / `:windo` / `:tabdo` | Vim 内置命令 | 分别对列出缓冲区、窗口、标签页执行命令，如 `:windo set number` |

### 12.3 查找、修改、标签、构建和差异

| 命令 | 所属组件 | 使用方法 |
|---|---|---|
| `:substitute` / `:s` | Vim 内置命令 | `:%s/old/new/c` 逐项确认替换；本配置 gdefault 已开启，默认行内全替换，想用常规语义先 `:set nogdefault` |
| `:global` / `:g` | Vim 内置命令 | `:g/^\/\//p` 打印注释行；`:g/^\s*$/d` 删除空行 |
| `:vglobal` / `:v` | Vim 内置命令 | `:v/keep/d` 删除不匹配 keep 的行 |
| `:nohlsearch` / `:noh` | Vim 内置命令 | 清除当前搜索高亮，后续搜索会再次高亮 |
| `:sort` | Vim 内置命令 | `:10,30sort` 排序；`:10,30sort u` 去重后排序；会改变内容 |
| `:join` / `:j` | Vim 内置命令 | `:10,12join` 合并行，按 join 默认规则加入空格；`join!` 不加空格 |
| `:copy` / `:t` | Vim 内置命令 | `:10,12copy 30` 把指定行复制到第 30 行之后 |
| `:move` / `:m` | Vim 内置命令 | `:10,12move 30` 移动到第 30 行之后 |
| `:delete` / `:d` | Vim 内置命令 | `:10,12delete` 删除范围；可用 u 撤销 |
| `:yank` / `:y` | Vim 内置命令 | `:10,12yank a` 把指定行复制到 a 寄存器 |
| `:put` | Vim 内置命令 | `:put a` 在当前行下插入 a 寄存器内容 |
| `:normal` | Vim 内置命令 | `:10,20normal! I//` 给行首加 //；`!` 忽略映射，避免 cl 等插件冲突 |
| `:undo` / `:redo` | Vim 内置命令 | 撤销/重做；普通模式 u/Ctrl+R 等价入口 |
| `:earlier` / `:later` | Vim 内置命令 | `:earlier 5m` 回到五分钟前撤销状态；`:later 5m` 向后移动 |
| `:undolist` | Vim 内置命令 | 显示撤销分支，不是操作日志的完整文本 |
| `:registers` / `:reg` | Vim 内置命令 | `:reg a +` 查看寄存器；可能显示剪贴板内容 |
| `:marks` | Vim 内置命令 | 查看已设置标记；`ma` 设置 a，`'a` 跳到标记行 |
| `:jumps` | Vim 内置命令 | 查看跳转列表，用 Ctrl+O/Ctrl+I 前后导航 |
| `:tag` | Vim 内置命令 | `:tag fifo` 跳标签定义 |
| `:tselect` | Vim 内置命令 | `:tselect fifo` 列出同名候选，输入编号回车 |
| `:tnext` / `:tprevious` | Vim 内置命令 | 同名标签候选前后切换 |
| `:pop` | Vim 内置命令 | 返回标签栈上一位置，类似 Ctrl+T |
| `:tags` | Vim 内置命令 | 显示标签跳转栈 |
| `:find` | Vim 内置命令 | `:find fifo.v` 从 path 选项指定的目录查找文件；先 `:set path?` 确认 |
| `:vimgrep` | Vim 内置命令 | `:vimgrep /signal/j **/*.v` 搜文件，结果进 quickfix；j 避免自动跳第一项 |
| `:grep` | Vim 内置接口 + 已配置外部构建/搜索工具 | `:grep pattern 文件` 调用 grepprg 外部工具，需工具可用；与内置 vimgrep 不同 |
| `:copen` / `:cclose` | Vim 内置命令 | 打开/关闭 quickfix 结果窗口 |
| `:cnext` / `:cprevious` | Vim 内置命令 | 在 quickfix 条目之间跳转；简称 cn/cp |
| `:clist` | Vim 内置命令 | 在命令输出显示 quickfix 条目 |
| `:make` | Vim 内置接口 + 已配置外部构建/搜索工具 | 执行 makeprg 并解析错误到 quickfix；当前默认 g++，需要外部工具 |
| `:lmake` / `:lopen` | Vim 内置接口 + 已配置外部构建/搜索工具 | 构建并使用当前窗口的 location list；lopen 打开它 |
| `:terminal` | Vim 内置终端 + 系统 shell | 打开终端缓冲区；Ctrl+W N 进入终端普通模式，i 返回输入；退出运行程序用其自身命令 |
| `:!` | Vim 外部命令入口 + 指定外部工具 | `:!ctags -R` 执行外部命令；`:10,20!sort` 用外部 sort 替换这些行，工具与语法依赖 Windows 环境 |
| `:diffsplit` | Vim 内置命令 | `:vert diffsplit old.v` 分屏比较 |
| `:diffthis` / `:diffoff` | Vim 内置命令 | 将当前窗口加入/移出 diff 模式；`diffoff!` 清除所有窗口 diff 状态 |
| `:diffupdate` | Vim 内置命令 | 重新计算差异 |
| `:diffget` / `:diffput` | Vim 内置命令 | 从其他版本取入/向其他版本推送当前差异；多窗口时可指定缓冲区编号，会修改文本 |

### 12.4 设置、扩展和诊断

| 命令 | 所属组件 | 使用方法 |
|---|---|---|
| `:set` | Vim 内置命令 | `:set number` 启用、`:set nonumber` 关闭、`:set number?` 查询；`:set number!` 切换 |
| `:setlocal` | Vim 内置命令 | `:setlocal sw=4` 只修改当前缓冲区/窗口选项 |
| `:setglobal` | Vim 内置命令 | `:setglobal sw=4` 修改全局默认，新缓冲区使用；当前局部值不一定变化 |
| `:options` | Vim 内置命令 | 打开选项浏览窗口 |
| `:colorscheme` | Vim 内置命令 | `:colorscheme desert` 换主题，Tab 列出本机主题 |
| `:syntax` | Vim 内置命令 | `:syntax on` 开启自动语法；`:syntax off` 关闭；`:syntax list` 查看规则 |
| `:filetype` | Vim 内置命令 | `:filetype plugin indent on` 开启检测、语言插件与缩进；查询用 `:filetype` |
| `:source` | Vim 内置命令 | `:source 脚本.vim` 执行本地脚本；主迁移配置不适宜反复 source，见第 8 节 |
| `:runtime` | Vim 内置命令 | `:runtime plugin/某文件.vim` 按 runtimepath 找脚本；`runtime!` 对所有匹配执行 |
| `:let` | Vim 内置命令 | `:let g:变量=值` 设置变量；插件选项需符合实际读取时机 |
| `:echo` | Vim 内置命令 | `:echo $VIMRUNTIME` 或 `:echo executable('ctags')` 输出表达式 |
| `:echomsg` | Vim 内置命令 | `:echomsg '提示'` 输出并保留到 messages |
| `:call` | Vim 内置命令 | `:call SetColorColumn()` 调用函数；参数以该函数定义为准 |
| `:execute` | Vim 内置命令 | 把表达式拼成 Ex 命令执行，用于可变路径；见 Ctags shellescape 示例 |
| `:command` | Vim 内置命令 | `:command` 列出用户命令；`:command! Hello echo 'hello'` 定义简单命令 |
| `:nmap` / `:imap` / `:xmap` | Vim 内置命令 | 分别查询/设置普通、插入、可视映射；`:nmap <F8>` 查看当前绑定 |
| `:nnoremap` / `:inoremap` / `:xnoremap` | Vim 内置命令 | 建立对应模式的非递归映射；示例 `:nnoremap <F6> :noh<CR>` |
| `:nunmap` / `:iunmap` / `:xunmap` | Vim 内置命令 | 删除对应模式映射；`:iunmap begin` 删除输入映射 |
| `:iabbrev` / `:iunabbrev` | Vim 内置命令 | `:iabbrev author MyName` 定义插入缩写；`:iunabbrev author` 删除 |
| `:autocmd` | Vim 内置命令 | `:autocmd FileType verilog` 查询事件；新规则应放具名组，见第 8 节 |
| `:augroup` | Vim 内置命令 | `:augroup PersonalSettings` 创建/进入组；配置结束用 `:augroup END` |
| `:verbose` | Vim 内置命令 | `:verbose set tags?`、`:verbose nmap <F8>` 显示最后设置来源 |
| `:messages` | Vim 内置命令 | 查看当前进程消息及错误记录 |
| `:scriptnames` | Vim 内置命令 | 列出实际加载脚本 |
| `:version` | Vim 内置命令 | 查看版本和编译能力 |
| `:checktime` | Vim 内置命令 | 检查磁盘文件是否被其他程序改动，与 autoread 配合 |
| `:mksession` | Vim 内置命令 | `:mksession layout.vim` 保存布局/文件等会话；恢复 `:source layout.vim`，不等于代码备份 |
| `:help` | Vim 内置命令 | `:help :命令` 查询 Ex 命令；普通键如 `:help gg`，选项如 `:help 'tags'` |
| `:helpgrep` | Vim 内置命令 | `:helpgrep ctags` 搜帮助并生成 quickfix，随后 copen/cn 浏览 |
| `:helptags` | Vim 内置命令 | `:helptags 目录/doc` 为本地帮助创建 tags；需要目录写权限 |

未在上述常用表中展开的全部原生命令和所有模式按键，可查附录 [内置命令逐条帮助导航](内置命令逐条帮助导航.md)。该导航为每条官方索引记录保留原始操作描述，并提供准确的逐条 `:help` 入口；复杂命令的完整参数和例外以本机对应帮助页为准，不能靠示例推断所有边界条件。

## 13. 每种组件是什么、如何开始使用

### 13.1 分清四种功能来源

| 来源 | 含义 | 示例与定制位置 |
|---|---|---|
| Vim 内置能力 | 编辑器本身支持，无需另装插件 | `:w`、`:s`、Ctrl+]、diff、终端；通过 user/vimrc 的 set 和映射定制 |
| Vim 自带脚本组件 | 随 Vim 9.2 安装的脚本，注册大写开头的用户命令 | netrw、matchit、TOhtml；不要直接修改新版运行库，选项放用户配置 |
| 迁移的用户插件 | 提供附加命令、菜单、映射及自动操作 | NERDTree、Tabular、TagList、Verilog 插件；文件位于 user/bundle 或 user/plugin |
| 外部工具 | Vim 调用独立 exe，其工作由该程序完成 | Ctags、g++、gdb；要确认程序存在、路径和调用参数 |

**同一操作可能跨组件。**例如 `:!ctags -R` 的 `:!` 属于 Vim，扫描属于 Universal Ctags；Ctrl+] 属于 Vim 标签导航；TagList 的侧栏属于 TagList 插件，但符号解析依赖 Ctags。改变 TagList 宽度不会改变 tags 文件生成范围，改变 Ctags 扫描参数也不会改变 Vim 的键位。

### 13.2 Universal Ctags：项目符号索引

**是什么：**外部 exe，安装在 `$VIMRUNTIME/user/tools/ctags/ctags.exe`；目录根部也放有同版 exe。**如何使用：**保存文件 → `:set noautochdir` → `:cd 工程根目录` → `:!ctags -R` → `:set tags=./tags;,tags` → 在模块名上 Ctrl+] → Ctrl+T 返回。**看到什么：**工程根目录出现 tags 文件，定义跳转可用。**如何定制：**第 10 节的 languages/exclude/-f 参数和 `\tg` 映射；不是修改 Vim exe。

### 13.3 TagList：当前文件符号侧栏

**是什么：**用户插件 `$VIMRUNTIME/user/bundle/taglist.vim`，调用 Ctags 解析文件。**如何使用：**打开并保存 top.v → `:TlistOpen` → Ctrl+W 后 l/h 移到符号窗口 → 在模块或信号条目上 Enter → 返回源码。修改后 `:TlistUpdate`；结束 `:TlistClose`。**看到什么：**当前文件符号按种类/名称显示，回车跳到源码位置。**如何定制：**Tlist_WinWidth、Tlist_Use_Right_Window、Tlist_Sort_Type；配置在 user/vimrc。TagList 不要求你先递归生成工程 tags，但跨文件 Ctrl+] 需要合适标签索引。

### 13.4 NERDTree：磁盘文件树

**是什么：**用户插件 `$VIMRUNTIME/user/bundle/nerdtree-master`，显示磁盘目录，不是已打开文件列表。**如何使用：**`:NERDTree 工程目录` 或 Ctrl+N → j/k 选目录 → Enter 展开 → 选文件 Enter 打开 → `:NERDTreeFind` 定位当前文件 → Ctrl+N 关闭。**看到什么：**目录树及磁盘文件。**如何定制：**NERDTreeWinSize 设置宽度；修改文件操作用 m 菜单，删除项会动磁盘文件。书签命令必须在树窗口使用。

### 13.5 BufExplorer：已经打开的文件列表

**是什么：**用户插件 `$VIMRUNTIME/user/bundle/bufexplorer.zip`；目录名带 .zip，但实际是已解压目录。**如何使用：**先打开几个源文件 → `:BufExplorer` → j/k 选条目 → Enter 切换；s 改排序、q 关闭。**看到什么：**Vim 缓冲区及修改状态。**如何定制：**用横/竖分屏命令选择布局，详细选项查其 doc/bufexplorer.txt。d 删除缓冲区，不删除磁盘文件；与 NERDTree 的删除功能不同。

### 13.6 WinManager：组合多个侧栏

**是什么：**用户插件 `$VIMRUNTIME/user/bundle/winmanager`，把文件浏览与缓冲区等浏览器组合显示。**如何使用：**源码窗口执行 `:WManager` → 浏览组合侧栏 → Enter 打开条目 → `:WMClose` 关闭，也可 wm 切换。**看到什么：**当前 FileExplorer 与 BufExplorer 组合侧栏。**如何定制：**winManagerWidth 和 winManagerWindowLayout；布局中的浏览器名字要对应已安装组件。它与 NERDTree 是不同的文件浏览方式，切勿把两者的窗口快捷键混用。

### 13.7 Tabular：按分隔符排齐文本

**是什么：**用户插件 `$VIMRUNTIME/user/bundle/tabular`，按正则拆分字段再对齐。**如何使用：**V 选中连续赋值行 → 按 : 自动出现选区范围 → 输入 `Tabularize /=` 并回车 → 检查等号列；u 可撤销。**看到什么：**文本空格调整，分隔符在同一列。**如何定制：**AddTabularPattern 保存常用规则，AddTabularPipeline 保存多步处理，声明放 user/after/plugin。未指定范围时可能扩大到相邻匹配行，严格限定用 `:10,20Tabularize /=`。

### 13.8 EasyAlign：交互式对齐

**是什么：**用户插件入口 `user/plugin/easy_align.vim` 和主体 `user/autoload/easy_align.vim`。**如何使用：**临时文件写几行等号表达式 → V 选择 → `:EasyAlign =` → 检查结果；或者 `:LiveEasyAlign` 按屏幕提示选规则。**看到什么：**选区按指定分隔符对齐。**如何定制：**在 after/plugin 中映射 ga 到 `<Plug>(EasyAlign)`；它与 Tabular 互相独立，不要把 Tabular 的模式参数当作 EasyAlign 参数。

### 13.9 NERDCommenter：语言相关的注释

**是什么：**用户插件 `$VIMRUNTIME/user/bundle/nerdcommenter-master`，根据 filetype 选择 //、/* */、# 等；vim-repeat 支持重复操作。**如何使用：**打开源码并 `:set ft?` 确认语言 → 普通 Backspace 注释当前行 → 再按取消；多行 V 选择后按反斜杠、c、Space 切换。**看到什么：**选区出现或移除语言注释符。**如何定制：**NERDSpaceDelims 控制空格；可视 Backspace 的映射见第 8 节。旧 Verilog 的 cl/cm 是另一插件的注释功能，和这个插件不同。

### 13.10 Indent-Guides：缩进参考线

**是什么：**用户插件 `$VIMRUNTIME/user/bundle/Indent-Guides`，用高亮显示缩进层级。**如何使用：**打开有多层缩进的代码 → `:IndentGuidesEnable` → 检查每层缩进的线/色块 → `:IndentGuidesDisable` 关闭；.ig 切换。**看到什么：**缩进位置的视觉辅助，不改变源码。**如何定制：**indent_guides_guide_size 控制宽度，enable_on_vim_startup 控制启动启用；代码实际缩进仍由 Vim 的 shiftwidth 等选项决定。

### 13.11 rainbow 与 matchparen：两种不同括号高亮

**rainbow 是什么：**用户脚本 `user/plugin/rainbow.vim`，不同嵌套层次有不同颜色。**使用：**打开含多层括号的代码 → `:RainbowToggle` → 查看层次颜色 → 再执行关闭。**定制：**rainbow_active、rainbow_guifgs 等配置，颜色变量须在脚本加载前设置。

**matchparen 是什么：**Vim 自带 `plugin/matchparen.vim`，仅强调光标附近成对括号。**使用：**把光标移到括号上观察配对高亮；`:NoMatchParen` 关闭、`:DoMatchParen` 开启。它不提供多层彩色效果，也不负责自动补上括号。

### 13.12 AutoComplPop：自动触发补全

**是什么：**用户脚本 `user/plugin/acp.vim` 和 `user/autoload/acp.vim`，自动触发 Vim 自身的补全机制。**如何使用：**临时文件先写几个重复单词 → `:AcpEnable` → i 进入插入模式输入相同前缀 → 候选出现时 Ctrl+N/P 选择、Ctrl+Y 接受、Ctrl+E 取消。**看到什么：**候选菜单；若没有可用候选，不一定是故障。**如何定制：**AcpDisable/Enable 临时启停；高级触发规则按本地 doc/acp.txt 配置。没有 LSP 的语义分析能力，不会因此自动获得整个项目所有定义的智能补全。

### 13.13 vlog_inst_gen：模块实例文本生成

**是什么：**用户脚本 `user/plugin/vlog_inst_gen.vim`，读取当前模块声明生成调用实例。**如何使用：**打开完整模块 → 普通模式 ,ig → 看输出 → 切换到目标模块 → p 粘贴 → 改实例名和端口连接 → 保存。**看到什么：**模块实例文本，不会替你验证连接逻辑。**如何定制：**,im 轮换输出模式；长期设置 g:vlog_inst_gen_mode 放 after/plugin，避免默认赋值覆盖。系统剪贴板交互和复杂语法需在实际工程确认。

### 13.14 automatic-for-Verilog：自动化、RTL 树及绘图

**是什么：**用户插件 `user/bundle/automatic-for-Verilog/ftplugin/verilog.vim`，随 verilog 文件类型加载，不是 Ctags 的功能。**如何使用：**打开含插件要求标记的模块 → `:set ft=verilog`（检测正确则无需重复）→ Shift+F1/F2/F3 执行端口/信号/实例生成 → 检查变化 → u 可撤销 → `:RtlTree` 查看可解析层次。绘图和 always 模板从 Draw/Always 菜单进入。**看到什么：**代码自动生成区、RTL 浏览或文本波形。**如何定制：**修改用户插件副本的 buffer 映射，或通过 after/ftplugin 设置语言选项；具体标记、菜单、语法边界和全局映射冲突见第 6 节。

### 13.15 Vundle：插件管理

**是什么：**用户插件 `user/bundle/Vundle`，负责声明和管理插件目录。**如何使用：**先 `:PluginList` 查看已声明项；需要新增时备份配置和组件 → 写官方仓库声明 → 重启 → `:PluginInstall` → 检查 messages 和实际功能。**看到什么：**安装管理窗口及日志。**如何定制：**Bundle/Plugin 声明和 bundle 路径；联网操作需要 Git、网络和有效仓库。PluginClean! 会删除目录，不应作为普通排错的第一步。

### 13.16 Vim 自带脚本组件的入门流程

| 组件与来源 | 怎么操作 | 输出与定制入口 |
|---|---|---|
| netrw 文件浏览，Vim 自带 plugin/pack | `:Explore 工程目录` → 选文件 Enter；`:Vexplore` 在竖分屏浏览 | 文件列表；设置 g:netrw_*，帮助 `:help netrw`；远程需外部工具 |
| matchit 结构匹配，pack/dist/opt/matchit | 在适配的语言结构起始处按 %，尝试跳到结束结构；MatchEnable/Disable 控制 | 光标跳转；规则来自 b:match_words，与彩色括号独立 |
| LogiPat 逻辑搜索，plugin/logiPat.vim | 临时文本含 clk/reset 的多行 → `:LogiPat "clk"&!"reset"` → n 继续 | 匹配同时满足条件的行；LogiPatFlags 控制 search 标志 |
| tohtml 导出，plugin/tohtml.vim | 打开代码并确认语法高亮 → `:%TOhtml` → 切到 HTML 缓冲区 → `:w code.html` | 磁盘 HTML 文件；用 g:html_*，帮助 `:help :TOhtml` |
| openPlugin，plugin/openPlugin.vim | `:Open 已存在文件` 或 `:URLOpen URL` | 由 Windows 关联应用打开，可能离开 Vim；不是文件编辑功能 |
| tutor，plugin/tutor.vim | `:Tutor`，按课程要求执行并看反馈 | 交互课程；Tab 补全课程名 |
| vimball 打包，plugin/vimballPlugin.vim | 查看可信 .vba → VimballList 审阅 → 必要时 UseVimball 安装 | 安装目录文件；先备份，移除按 RmVimball 安装记录 |
| tar/zip/gzip 归档组件，Vim 自带插件 | `:e archive.zip`/`:e archive.tar` 浏览支持的归档；解包命令另见第 11 节 | 归档内容或解包文件；依赖相应外部工具，普通打开不等于安装 |
| spellfile 拼写资源下载，plugin/spellfile.vim | `:setlocal spell spelllang=en`，缺字典时按提示处理 | 拼写高亮及可能的字典下载；字典来源/网络需可用 |
| manpager，plugin/manpager.vim | 仅在 man 传入帮助内容时 MANPAGER 整理显示 | 手册阅读缓冲区；Windows 通常还需 man 环境 |
| getscript，plugin/getscriptPlugin.vim | GetLatestVimScripts 按旧记录更新；日常不代替 Vundle | 旧脚本下载器，联网兼容性未验证 |

### 13.17 自定义配置功能：不是独立插件

| 功能 | 来源 | 如何使用与修改 |
|---|---|---|
| 自动文件头 | user/vimrc 的 SetTitle 和 BufNewFile | 新建未存在的 .c/.cpp/.h/.sh/.java 文件触发；作者/邮箱在函数中修改 |
| 日期输入 | user/vimrc 的插入 F1 映射 | i 模式按 F1 插入日期；改 strftime 格式 |
| header 长模板 | user/vimrc 的 ab header | 插入模式输入 header 后空格/回车；模板文本就在此声明中 |
| begin/end 和闭合符越过 | user/vimrc 的 inoremap/ClosePair | 插入 begin 展开；右侧已有 )/] 时输入相同符号可越过；改/删除输入映射 |
| 列参考线 | user/vimrc 的 SetColorColumn | 光标移到目标列后 ,ch；改 colorcolumn 或函数 |
| 组合对齐 | user/vimrc 的 Tabularize* 函数 | ,i/,o/,s 等依次执行 Tabular 对齐；组合函数本身来自个人配置 |
| 编译运行/调试 | user/vimrc 函数 + 外部编译器 | F5 或 call Rungdb；需工具与 Windows 参数适配，当前未端到端验证 |

因此“快捷键是谁的功能”也要分层理解：个人配置定义按键，插件/内置命令实现操作，外部工具完成扫描或构建。修改键位通常改 user 配置；修改扫描规则改 Ctags 参数；修改语言生成算法才需要修改 Verilog 用户插件源码。

## 14. 按图片形式整理：用户命令操作卡

以下按图片的结构逐条展开第 11 节全部命令：所属组件 → 各部分含义 → 使用代码 → 操作说明。默认在 Vim 中先按 Esc 再输入命令并回车。示例中的工程文件、书签、主机、变量和包名是占位，执行前按说明准备；不要直接对真实工程试验安装、删除或远程写入。

### 14.0 `:!ctags -R`：图片中的整理范例

它属于 **Universal Ctags 标签生成工具** 的功能，Vim 的 `:!` 负责调用这个外部程序。

各部分含义：

- `:`：进入 Vim 命令行。
- `!`：执行外部程序，随后内容按配置的系统 shell 规则处理。
- `ctags`：扫描磁盘源代码，提取模块、函数、变量等符号索引。
- `-R`：递归扫描当前目录及子目录，默认在当前目录生成或重写名为 `tags` 的文件。

在工程中使用：

```vim
:wall
:set noautochdir
:cd D:/你的工程目录
:pwd
:!ctags -R
:set tags=./tags;,tags
```

先保存代码，再关闭自动切换目录并进入工程根目录，避免只扫描当前文件所在的子目录。普通模式依次按 ct 也会用已配置的 Ctags 路径执行递归扫描。生成后在模块/函数名上按 Ctrl+] 跳定义，Ctrl+T 返回，同名定义用 `:tselect 名称` 选择。文件修改后需再次生成；更多参数、定制与排错见第 10 节。

### 14.1 `:AcpEnable`

它属于 **AutoComplPop 自动补全** 的功能。

**作用：**`:AcpEnable`，启用自动补全

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `AcpEnable`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:AcpEnable
```

启用后需进入插入模式并输入已有词前缀才会出现候选；关闭/锁定后不再自动触发。Ctrl+N/P 选择，Ctrl+Y 接受，Ctrl+E 取消。

### 14.2 `:AcpDisable`

它属于 **AutoComplPop 自动补全** 的功能。

**作用：**`:AcpDisable`，停用自动补全

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `AcpDisable`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:AcpDisable
```

启用后需进入插入模式并输入已有词前缀才会出现候选；关闭/锁定后不再自动触发。Ctrl+N/P 选择，Ctrl+Y 接受，Ctrl+E 取消。

### 14.3 `:AcpLock`

它属于 **AutoComplPop 自动补全** 的功能。

**作用：**`:AcpLock`，增加一次锁计数以临时禁止触发；每次需对应一次解锁

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `AcpLock`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:AcpLock
```

启用后需进入插入模式并输入已有词前缀才会出现候选；关闭/锁定后不再自动触发。Ctrl+N/P 选择，Ctrl+Y 接受，Ctrl+E 取消。

### 14.4 `:AcpUnlock`

它属于 **AutoComplPop 自动补全** 的功能。

**作用：**`:AcpUnlock`，减少一次锁计数；无锁时调用会抛出 not locked

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `AcpUnlock`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:AcpUnlock
```

启用后需进入插入模式并输入已有词前缀才会出现候选；关闭/锁定后不再自动触发。Ctrl+N/P 选择，Ctrl+Y 接受，Ctrl+E 取消。

### 14.5 `:AutoComplPopEnable`

它属于 **AutoComplPop 自动补全** 的功能。

**作用：**`:AutoComplPopEnable`，AcpEnable 的旧别名

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `AutoComplPopEnable`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:AutoComplPopEnable
```

启用后需进入插入模式并输入已有词前缀才会出现候选；关闭/锁定后不再自动触发。Ctrl+N/P 选择，Ctrl+Y 接受，Ctrl+E 取消。

### 14.6 `:AutoComplPopDisable`

它属于 **AutoComplPop 自动补全** 的功能。

**作用：**`:AutoComplPopDisable`，AcpDisable 的旧别名

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `AutoComplPopDisable`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:AutoComplPopDisable
```

启用后需进入插入模式并输入已有词前缀才会出现候选；关闭/锁定后不再自动触发。Ctrl+N/P 选择，Ctrl+Y 接受，Ctrl+E 取消。

### 14.7 `:AutoComplPopLock`

它属于 **AutoComplPop 自动补全** 的功能。

**作用：**`:AutoComplPopLock`，AcpLock 的旧别名

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `AutoComplPopLock`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:AutoComplPopLock
```

启用后需进入插入模式并输入已有词前缀才会出现候选；关闭/锁定后不再自动触发。Ctrl+N/P 选择，Ctrl+Y 接受，Ctrl+E 取消。

### 14.8 `:AutoComplPopUnlock`

它属于 **AutoComplPop 自动补全** 的功能。

**作用：**`:AutoComplPopUnlock`，AcpUnlock 的旧别名，仍要求已有锁计数

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `AutoComplPopUnlock`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:AutoComplPopUnlock
```

启用后需进入插入模式并输入已有词前缀才会出现候选；关闭/锁定后不再自动触发。Ctrl+N/P 选择，Ctrl+Y 接受，Ctrl+E 取消。

### 14.9 `:IndentGuidesEnable`

它属于 **Indent-Guides 缩进引导线** 的功能。

**作用：**`:IndentGuidesEnable`，启用缩进线

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `IndentGuidesEnable`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:IndentGuidesEnable
```

在有多层缩进的文件中观察辅助线是否出现；这些操作不改源码，线条效果与主题和缩进宽度有关。

### 14.10 `:IndentGuidesDisable`

它属于 **Indent-Guides 缩进引导线** 的功能。

**作用：**`:IndentGuidesDisable`，停用缩进线

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `IndentGuidesDisable`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:IndentGuidesDisable
```

在有多层缩进的文件中观察辅助线是否出现；这些操作不改源码，线条效果与主题和缩进宽度有关。

### 14.11 `:IndentGuidesToggle`

它属于 **Indent-Guides 缩进引导线** 的功能。

**作用：**`:IndentGuidesToggle`，在启停状态间切换

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `IndentGuidesToggle`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:IndentGuidesToggle
```

在有多层缩进的文件中观察辅助线是否出现；这些操作不改源码，线条效果与主题和缩进宽度有关。

### 14.12 `:Tabularize`

它属于 **Tabular 对齐插件** 的功能。

**作用：**`:1,10Tabularize /=`，按等号对齐指定行；参数也可为保存的模式名

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `Tabularize`：命令名，大小写必须与上文相同。
- `1,2`：只处理第 1–2 行，可改成实际范围；`%` 表示全文件。
- `/=`：以等号作为匹配分隔符；复杂表达式按 Vim 正则书写。

使用示例：

```vim
" 在临时文件准备至少两行需要对齐的文本；无名规则声明无需选区。
:1,2Tabularize /=
```

对齐类命令会改变空格，执行后检查分隔符位置；u 可撤销。命名规则命令只注册规则，要再调用 Tabularize 才处理文本。

### 14.13 `:AddTabularPattern`

它属于 **Tabular 对齐插件** 的功能。

**作用：**`:AddTabularPattern first_comma /^[^,]*\zs,/r0c0l0`，保存命名模式；使用 `:Tabularize first_comma`；`!` 允许覆盖同名项

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `AddTabularPattern`：命令名，大小写必须与上文相同。
- `first_comma`：保存的规则名，可自行改名。
- `/^[^,]*\zs,/`：只以每行第一个逗号为对齐位置。
- `r0c0l0`：重复指定字段的右/中/左对齐及间距格式，细节见 Tabular 本地帮助。

使用示例：

```vim
" 在临时文件准备至少两行需要对齐的文本；无名规则声明无需选区。
:AddTabularPattern first_comma /^[^,]*\zs,/r0c0l0
:1,2Tabularize first_comma
```

对齐类命令会改变空格，执行后检查分隔符位置；u 可撤销。命名规则命令只注册规则，要再调用 Tabularize 才处理文本。

### 14.14 `:AddTabularPipeline`

它属于 **Tabular 对齐插件** 的功能。

**作用：**创建命名多步对齐流水线，语法 `{名称} {正则} {表达式列表}`，每个表达式操作变量 lines；见下方实例；`!` 覆盖同名项

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `AddTabularPipeline`：命令名，大小写必须与上文相同。
- `eq_pipe`：流水线名；后续用 `:Tabularize eq_pipe` 调用。
- `/=/`：用于识别参与处理的等号行，必须有结束斜杠。
- `tabular#TabularizeStrings(...)`：处理 a:lines 文本列表的表达式；多步之间用 `|` 分隔。

使用示例：

```vim
" 在临时文件准备至少两行需要对齐的文本；无名规则声明无需选区。
:AddTabularPipeline eq_pipe /=/ tabular#TabularizeStrings(a:lines, "=", "l1")
:1,2Tabularize eq_pipe
```

对齐类命令会改变空格，执行后检查分隔符位置；u 可撤销。命名规则命令只注册规则，要再调用 Tabularize 才处理文本。

### 14.15 `:EasyAlign`

它属于 **EasyAlign 对齐插件** 的功能。

**作用：**`:1,10EasyAlign =`，指定行按等号对齐；省略参数进入交互选择分隔符；`!` 切换对齐方向行为，详细规则按插件版本

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `EasyAlign`：命令名，大小写必须与上文相同。
- `1,2`：指定处理范围。
- `=`：交互对齐的分隔符，不是赋值表达式。

使用示例：

```vim
" 在临时文件准备至少两行需要对齐的文本；无名规则声明无需选区。
:1,2EasyAlign =
```

对齐类命令会改变空格，执行后检查分隔符位置；u 可撤销。命名规则命令只注册规则，要再调用 Tabularize 才处理文本。

### 14.16 `:LiveEasyAlign`

它属于 **EasyAlign 对齐插件** 的功能。

**作用：**`:1,10LiveEasyAlign`，对范围进行实时交互对齐；按提示选分隔符，退出后核实结果

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `LiveEasyAlign`：命令名，大小写必须与上文相同。
- `1,2`：指定处理范围。
- `=`：指定等号分隔符；也可不写分隔符，按插件提示交互选择。

使用示例：

```vim
" 在临时文件准备至少两行需要对齐的文本；无名规则声明无需选区。
:1,2LiveEasyAlign =
```

对齐类命令会改变空格，执行后检查分隔符位置；u 可撤销。命名规则命令只注册规则，要再调用 Tabularize 才处理文本。

### 14.17 `:VlogInstGen`

它属于 **vlog_inst_gen 实例生成插件** 的功能。

**作用：**`:VlogInstGen`，解析当前模块并生成实例；无参数

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `VlogInstGen`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
" 先打开完整的 Verilog 模块/工程文件，按第 6 节准备。
:VlogInstGen
```

生成命令输出实例到默认寄存器/剪贴板，可在目标文件用 p 粘贴；模式命令只切换输出方式，具体模式见第 6 节。

### 14.18 `:VlogInstMod`

它属于 **vlog_inst_gen 实例生成插件** 的功能。

**作用：**`:VlogInstMod`，轮换实例输出模式；无参数

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `VlogInstMod`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
" 先打开完整的 Verilog 模块/工程文件，按第 6 节准备。
:VlogInstMod
```

生成命令输出实例到默认寄存器/剪贴板，可在目标文件用 p 粘贴；模式命令只切换输出方式，具体模式见第 6 节。

### 14.19 `:Tlist`

它属于 **TagList 符号侧栏（调用 Ctags）** 的功能。

**作用：**`:Tlist`，TlistToggle 别名

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `Tlist`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
" 先打开并保存对应源码；查询原型时先让 TagList 处理文件。
:Tlist
```

打开、更新及跳转类命令依赖源码可解析和 Ctags 可执行；会话、调试与锁定类命令各按“作用”检查文件/日志/状态，不生成工程 tags。

### 14.20 `:TlistToggle`

它属于 **TagList 符号侧栏（调用 Ctags）** 的功能。

**作用：**`:TlistToggle`，打开/关闭符号窗口

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `TlistToggle`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
" 先打开并保存对应源码；查询原型时先让 TagList 处理文件。
:TlistToggle
```

打开、更新及跳转类命令依赖源码可解析和 Ctags 可执行；会话、调试与锁定类命令各按“作用”检查文件/日志/状态，不生成工程 tags。

### 14.21 `:TlistOpen`

它属于 **TagList 符号侧栏（调用 Ctags）** 的功能。

**作用：**`:TlistOpen`，明确打开

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `TlistOpen`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
" 先打开并保存对应源码；查询原型时先让 TagList 处理文件。
:TlistOpen
```

打开、更新及跳转类命令依赖源码可解析和 Ctags 可执行；会话、调试与锁定类命令各按“作用”检查文件/日志/状态，不生成工程 tags。

### 14.22 `:TlistClose`

它属于 **TagList 符号侧栏（调用 Ctags）** 的功能。

**作用：**`:TlistClose`，明确关闭

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `TlistClose`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
" 先打开并保存对应源码；查询原型时先让 TagList 处理文件。
:TlistClose
```

打开、更新及跳转类命令依赖源码可解析和 Ctags 可执行；会话、调试与锁定类命令各按“作用”检查文件/日志/状态，不生成工程 tags。

### 14.23 `:TlistUpdate`

它属于 **TagList 符号侧栏（调用 Ctags）** 的功能。

**作用：**`:TlistUpdate`，重新解析当前文件

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `TlistUpdate`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
" 先打开并保存对应源码；查询原型时先让 TagList 处理文件。
:TlistUpdate
```

打开、更新及跳转类命令依赖源码可解析和 Ctags 可执行；会话、调试与锁定类命令各按“作用”检查文件/日志/状态，不生成工程 tags。

### 14.24 `:TlistAddFiles`

它属于 **TagList 符号侧栏（调用 Ctags）** 的功能。

**作用：**`:TlistAddFiles rtl/top.v rtl/fifo.v`，把文件加入符号列表

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `TlistAddFiles`：命令名，大小写必须与上文相同。
- `rtl/top.v rtl/fifo.v`：两个文件路径，空格分隔；路径必须存在。

使用示例：

```vim
" 先打开并保存对应源码；查询原型时先让 TagList 处理文件。
:TlistAddFiles rtl/top.v rtl/fifo.v
```

打开、更新及跳转类命令依赖源码可解析和 Ctags 可执行；会话、调试与锁定类命令各按“作用”检查文件/日志/状态，不生成工程 tags。

### 14.25 `:TlistAddFilesRecursive`

它属于 **TagList 符号侧栏（调用 Ctags）** 的功能。

**作用：**`:TlistAddFilesRecursive rtl`，递归加入目录文件；可用插件支持的筛选参数，见帮助

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `TlistAddFilesRecursive`：命令名，大小写必须与上文相同。
- `rtl`：递归加入的目录，基于当前工作目录解析。

使用示例：

```vim
" 先打开并保存对应源码；查询原型时先让 TagList 处理文件。
:TlistAddFilesRecursive rtl
```

打开、更新及跳转类命令依赖源码可解析和 Ctags 可执行；会话、调试与锁定类命令各按“作用”检查文件/日志/状态，不生成工程 tags。

### 14.26 `:TlistHighlightTag`

它属于 **TagList 符号侧栏（调用 Ctags）** 的功能。

**作用：**`:TlistHighlightTag`，高亮当前光标所在符号

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `TlistHighlightTag`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
" 先打开并保存对应源码；查询原型时先让 TagList 处理文件。
:TlistHighlightTag
```

打开、更新及跳转类命令依赖源码可解析和 Ctags 可执行；会话、调试与锁定类命令各按“作用”检查文件/日志/状态，不生成工程 tags。

### 14.27 `:TlistSync`

它属于 **TagList 符号侧栏（调用 Ctags）** 的功能。

**作用：**`:TlistSync`，TlistHighlightTag 别名

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `TlistSync`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
" 先打开并保存对应源码；查询原型时先让 TagList 处理文件。
:TlistSync
```

打开、更新及跳转类命令依赖源码可解析和 Ctags 可执行；会话、调试与锁定类命令各按“作用”检查文件/日志/状态，不生成工程 tags。

### 14.28 `:TlistLock`

它属于 **TagList 符号侧栏（调用 Ctags）** 的功能。

**作用：**`:TlistLock`，暂停列表自动更新

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `TlistLock`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
" 先打开并保存对应源码；查询原型时先让 TagList 处理文件。
:TlistLock
```

打开、更新及跳转类命令依赖源码可解析和 Ctags 可执行；会话、调试与锁定类命令各按“作用”检查文件/日志/状态，不生成工程 tags。

### 14.29 `:TlistUnlock`

它属于 **TagList 符号侧栏（调用 Ctags）** 的功能。

**作用：**`:TlistUnlock`，恢复自动更新

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `TlistUnlock`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
" 先打开并保存对应源码；查询原型时先让 TagList 处理文件。
:TlistUnlock
```

打开、更新及跳转类命令依赖源码可解析和 Ctags 可执行；会话、调试与锁定类命令各按“作用”检查文件/日志/状态，不生成工程 tags。

### 14.30 `:TlistSessionSave`

它属于 **TagList 符号侧栏（调用 Ctags）** 的功能。

**作用：**`:TlistSessionSave taglist.session`，保存符号列表会话，不保存代码内容

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `TlistSessionSave`：命令名，大小写必须与上文相同。
- `taglist.session`：保存列表会话的文件名，不是源代码文件。

使用示例：

```vim
" 先打开并保存对应源码；查询原型时先让 TagList 处理文件。
:TlistSessionSave taglist.session
```

打开、更新及跳转类命令依赖源码可解析和 Ctags 可执行；会话、调试与锁定类命令各按“作用”检查文件/日志/状态，不生成工程 tags。

### 14.31 `:TlistSessionLoad`

它属于 **TagList 符号侧栏（调用 Ctags）** 的功能。

**作用：**`:TlistSessionLoad taglist.session`，加载已保存会话

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `TlistSessionLoad`：命令名，大小写必须与上文相同。
- `taglist.session`：此前保存的会话文件，必须存在。

使用示例：

```vim
" 先打开并保存对应源码；查询原型时先让 TagList 处理文件。
:TlistSessionLoad taglist.session
```

打开、更新及跳转类命令依赖源码可解析和 Ctags 可执行；会话、调试与锁定类命令各按“作用”检查文件/日志/状态，不生成工程 tags。

### 14.32 `:TlistShowTag`

它属于 **TagList 符号侧栏（调用 Ctags）** 的功能。

**作用：**`:TlistShowTag` 显示当前标签；`:TlistShowTag rtl/top.v 100` 查询指定文件第 100 行附近标签，文件需已被处理

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `TlistShowTag`：命令名，大小写必须与上文相同。
- 可接收多个参数；省略参数时的行为和适用场景见下文。

使用示例：

```vim
" 先打开并保存对应源码；查询原型时先让 TagList 处理文件。
:TlistShowTag
```

打开、更新及跳转类命令依赖源码可解析和 Ctags 可执行；会话、调试与锁定类命令各按“作用”检查文件/日志/状态，不生成工程 tags。

### 14.33 `:TlistShowPrototype`

它属于 **TagList 符号侧栏（调用 Ctags）** 的功能。

**作用：**`:TlistShowPrototype` 显示当前标签原型；也接受文件和行号，如 `:TlistShowPrototype main.c 50`

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `TlistShowPrototype`：命令名，大小写必须与上文相同。
- 可接收多个参数；省略参数时的行为和适用场景见下文。

使用示例：

```vim
" 先打开并保存对应源码；查询原型时先让 TagList 处理文件。
:TlistShowPrototype
```

打开、更新及跳转类命令依赖源码可解析和 Ctags 可执行；会话、调试与锁定类命令各按“作用”检查文件/日志/状态，不生成工程 tags。

### 14.34 `:TlistDebug`

它属于 **TagList 符号侧栏（调用 Ctags）** 的功能。

**作用：**`:TlistDebug [日志文件]`，启用调试日志；无文件时存入插件内存

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `TlistDebug`：命令名，大小写必须与上文相同。
- 允许省略参数或提供一个参数；示例采用下述形式，其他形式见第 11 节。

使用示例：

```vim
" 先打开并保存对应源码；查询原型时先让 TagList 处理文件。
:TlistDebug
```

打开、更新及跳转类命令依赖源码可解析和 Ctags 可执行；会话、调试与锁定类命令各按“作用”检查文件/日志/状态，不生成工程 tags。

### 14.35 `:TlistMessages`

它属于 **TagList 符号侧栏（调用 Ctags）** 的功能。

**作用：**`:TlistMessages`，显示调试记录

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `TlistMessages`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
" 先打开并保存对应源码；查询原型时先让 TagList 处理文件。
:TlistMessages
```

打开、更新及跳转类命令依赖源码可解析和 Ctags 可执行；会话、调试与锁定类命令各按“作用”检查文件/日志/状态，不生成工程 tags。

### 14.36 `:TlistUndebug`

它属于 **TagList 符号侧栏（调用 Ctags）** 的功能。

**作用：**`:TlistUndebug`，关闭调试

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `TlistUndebug`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
" 先打开并保存对应源码；查询原型时先让 TagList 处理文件。
:TlistUndebug
```

打开、更新及跳转类命令依赖源码可解析和 Ctags 可执行；会话、调试与锁定类命令各按“作用”检查文件/日志/状态，不生成工程 tags。

### 14.37 `:BufExplorer`

它属于 **BufExplorer 缓冲区管理** 的功能。

**作用：**`:BufExplorer`，当前窗口显示缓冲区列表

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `BufExplorer`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:BufExplorer
```

列表显示已经打开的缓冲区，Enter 切换，q 退出，F1 查看窗口键位；它不会扫描全部工程磁盘文件。

### 14.38 `:BufExplorerHorizontalSplit`

它属于 **BufExplorer 缓冲区管理** 的功能。

**作用：**`:BufExplorerHorizontalSplit`，水平分屏显示列表

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `BufExplorerHorizontalSplit`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:BufExplorerHorizontalSplit
```

列表显示已经打开的缓冲区，Enter 切换，q 退出，F1 查看窗口键位；它不会扫描全部工程磁盘文件。

### 14.39 `:BufExplorerVerticalSplit`

它属于 **BufExplorer 缓冲区管理** 的功能。

**作用：**`:BufExplorerVerticalSplit`，垂直分屏显示列表

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `BufExplorerVerticalSplit`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:BufExplorerVerticalSplit
```

列表显示已经打开的缓冲区，Enter 切换，q 退出，F1 查看窗口键位；它不会扫描全部工程磁盘文件。

### 14.40 `:WMToggle`

它属于 **WinManager 窗口管理** 的功能。

**作用：**`:WMToggle`，打开/关闭组合侧栏

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `WMToggle`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
" 窗口导航需要先打开侧栏；WManager/WMToggle/WMClose 自身无需此步骤。
:WMToggle
```

执行后按上述用途检查结果；窗口命令观察窗口和焦点，状态命令检查是否启停，文本处理命令核实实际变化。

### 14.41 `:WManager`

它属于 **WinManager 窗口管理** 的功能。

**作用：**`:WManager`，打开组合侧栏

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `WManager`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
" 窗口导航需要先打开侧栏；WManager/WMToggle/WMClose 自身无需此步骤。
:WManager
```

执行后按上述用途检查结果；窗口命令观察窗口和焦点，状态命令检查是否启停，文本处理命令核实实际变化。

### 14.42 `:WMClose`

它属于 **WinManager 窗口管理** 的功能。

**作用：**`:WMClose`，关闭组合侧栏

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `WMClose`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
" 窗口导航需要先打开侧栏；WManager/WMToggle/WMClose 自身无需此步骤。
:WMClose
```

执行后按上述用途检查结果；窗口命令观察窗口和焦点，状态命令检查是否启停，文本处理命令核实实际变化。

### 14.43 `:FirstExplorerWindow`

它属于 **WinManager 窗口管理** 的功能。

**作用：**`:FirstExplorerWindow`，焦点移到第一个浏览器窗口；需侧栏已打开

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `FirstExplorerWindow`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
" 窗口导航需要先打开侧栏；WManager/WMToggle/WMClose 自身无需此步骤。
:FirstExplorerWindow
```

执行后按上述用途检查结果；窗口命令观察窗口和焦点，状态命令检查是否启停，文本处理命令核实实际变化。

### 14.44 `:BottomExplorerWindow`

它属于 **WinManager 窗口管理** 的功能。

**作用：**`:BottomExplorerWindow`，焦点移到最后一个浏览器窗口

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `BottomExplorerWindow`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
" 窗口导航需要先打开侧栏；WManager/WMToggle/WMClose 自身无需此步骤。
:BottomExplorerWindow
```

执行后按上述用途检查结果；窗口命令观察窗口和焦点，状态命令检查是否启停，文本处理命令核实实际变化。

### 14.45 `:WinManagerGotoNextInGroup`

它属于 **WinManager 窗口管理** 的功能。

**作用：**`:WinManagerGotoNextInGroup 'FileExplorer'`，按浏览器名称切换组内下一个浏览器，名称必须加单引号，供高级布局使用

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `WinManagerGotoNextInGroup`：命令名，大小写必须与上文相同。
- 'FileExplorer'：浏览器名称字符串，单引号必需，不是窗口编号。

使用示例：

```vim
" 窗口导航需要先打开侧栏；WManager/WMToggle/WMClose 自身无需此步骤。
:WinManagerGotoNextInGroup 'FileExplorer'
```

执行后按上述用途检查结果；窗口命令观察窗口和焦点，状态命令检查是否启停，文本处理命令核实实际变化。

### 14.46 `:WinManagerGotoPrevInGroup`

它属于 **WinManager 窗口管理** 的功能。

**作用：**`:WinManagerGotoPrevInGroup 'FileExplorer'`，原意为同组反向切换；旧源码的可选参数判断疑似错误，可能仍向前，未验证

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `WinManagerGotoPrevInGroup`：命令名，大小写必须与上文相同。
- 'FileExplorer'：浏览器名称字符串；旧实现的反向参数处理存在疑点。

使用示例：

```vim
" 窗口导航需要先打开侧栏；WManager/WMToggle/WMClose 自身无需此步骤。
:WinManagerGotoPrevInGroup 'FileExplorer'
```

执行后按上述用途检查结果；窗口命令观察窗口和焦点，状态命令检查是否启停，文本处理命令核实实际变化。

### 14.47 `:SVarValueWinManager`

它属于 **WinManager 窗口管理** 的功能。

**作用：**`:SVarValueWinManager 'MRUList'`，查看指定 WinManager 内部变量，非日常操作

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `SVarValueWinManager`：命令名，大小写必须与上文相同。
- 'MRUList'：需要查看的插件内部变量名，不含 s: 前缀。

使用示例：

```vim
" 窗口导航需要先打开侧栏；WManager/WMToggle/WMClose 自身无需此步骤。
:SVarValueWinManager 'MRUList'
```

执行后按上述用途检查结果；窗口命令观察窗口和焦点，状态命令检查是否启停，文本处理命令核实实际变化。

### 14.48 `:RainbowLoad`

它属于 **rainbow 彩色括号插件** 的功能。

**作用：**`:RainbowLoad`，加载当前缓冲区彩色括号规则

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `RainbowLoad`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:RainbowLoad
```

执行后按上述用途检查结果；窗口命令观察窗口和焦点，状态命令检查是否启停，文本处理命令核实实际变化。

### 14.49 `:RainbowToggle`

它属于 **rainbow 彩色括号插件** 的功能。

**作用：**`:RainbowToggle`，切换当前缓冲区着色

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `RainbowToggle`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:RainbowToggle
```

执行后按上述用途检查结果；窗口命令观察窗口和焦点，状态命令检查是否启停，文本处理命令核实实际变化。

### 14.50 `:RtlTree`

它属于 **automatic-for-Verilog 自动化插件** 的功能。

**作用：**`:RtlTree`，打开/关闭旧 Verilog 插件层次树；需要工程模块可被查找

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `RtlTree`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
" 先打开完整的 Verilog 模块/工程文件，按第 6 节准备。
:RtlTree
```

执行后按上述用途检查结果；窗口命令观察窗口和焦点，状态命令检查是否启停，文本处理命令核实实际变化。

### 14.51 `:DiffOrig`

它属于 **Vim 自带示例配置（调用内置 diff）** 的功能。

**作用：**`:DiffOrig`，把当前未保存缓冲区与磁盘原文件对比；原文件不被写入

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `DiffOrig`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:DiffOrig
```

执行后按上述用途检查结果；窗口命令观察窗口和焦点，状态命令检查是否启停，文本处理命令核实实际变化。

### 14.52 `:NERDTree`

它属于 **NERDTree 文件树插件** 的功能。

**作用：**`:NERDTree [目录]`，在当前标签页创建树；例如 `:NERDTree D:/Projects/rtl_demo`

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `NERDTree`：命令名，大小写必须与上文相同。
- 允许省略参数或提供一个参数；示例采用下述形式，其他形式见第 11 节。
- `.`：当前工作目录，先用 `:pwd` 确认所在位置。

使用示例：

```vim
:NERDTree .
```

树显示磁盘目录；Enter 打开文件，Ctrl+W 切回源码。VCS 变体寻找版本库根，不提供 Git 状态分析；书签需事先保存。

### 14.53 `:NERDTreeToggle`

它属于 **NERDTree 文件树插件** 的功能。

**作用：**`:NERDTreeToggle [目录]`，切换树显示

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `NERDTreeToggle`：命令名，大小写必须与上文相同。
- 允许省略参数或提供一个参数；示例采用下述形式，其他形式见第 11 节。
- `.`：当前工作目录，先用 `:pwd` 确认所在位置。

使用示例：

```vim
:NERDTreeToggle .
```

树显示磁盘目录；Enter 打开文件，Ctrl+W 切回源码。VCS 变体寻找版本库根，不提供 Git 状态分析；书签需事先保存。

### 14.54 `:NERDTreeClose`

它属于 **NERDTree 文件树插件** 的功能。

**作用：**`:NERDTreeClose`，关闭当前标签页树

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `NERDTreeClose`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:NERDTreeClose
```

树显示磁盘目录；Enter 打开文件，Ctrl+W 切回源码。VCS 变体寻找版本库根，不提供 Git 状态分析；书签需事先保存。

### 14.55 `:NERDTreeFocus`

它属于 **NERDTree 文件树插件** 的功能。

**作用：**`:NERDTreeFocus`，焦点移至树，必要时创建

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `NERDTreeFocus`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:NERDTreeFocus
```

树显示磁盘目录；Enter 打开文件，Ctrl+W 切回源码。VCS 变体寻找版本库根，不提供 Git 状态分析；书签需事先保存。

### 14.56 `:NERDTreeFind`

它属于 **NERDTree 文件树插件** 的功能。

**作用：**`:NERDTreeFind [文件]`，定位指定文件；无参数定位当前文件

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `NERDTreeFind`：命令名，大小写必须与上文相同。
- 允许省略参数或提供一个参数；示例采用下述形式，其他形式见第 11 节。

使用示例：

```vim
:NERDTreeFind
```

树显示磁盘目录；Enter 打开文件，Ctrl+W 切回源码。VCS 变体寻找版本库根，不提供 Git 状态分析；书签需事先保存。

### 14.57 `:NERDTreeCWD`

它属于 **NERDTree 文件树插件** 的功能。

**作用：**`:NERDTreeCWD`，以当前工作目录建立/调整树

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `NERDTreeCWD`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:NERDTreeCWD
```

树显示磁盘目录；Enter 打开文件，Ctrl+W 切回源码。VCS 变体寻找版本库根，不提供 Git 状态分析；书签需事先保存。

### 14.58 `:NERDTreeFromBookmark`

它属于 **NERDTree 文件树插件** 的功能。

**作用：**`:NERDTreeFromBookmark 工程名`，打开已保存书签对应目录；书签必须存在

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `NERDTreeFromBookmark`：命令名，大小写必须与上文相同。
- `rtl_demo`：书签名，必须与树窗口中 Bookmark 保存的名字相同。

使用示例：

```vim
" 先在树窗口选中目录，执行 :Bookmark rtl_demo 保存书签。
:NERDTreeFromBookmark rtl_demo
```

树显示磁盘目录；Enter 打开文件，Ctrl+W 切回源码。VCS 变体寻找版本库根，不提供 Git 状态分析；书签需事先保存。

### 14.59 `:NERDTreeMirror`

它属于 **NERDTree 文件树插件** 的功能。

**作用：**`:NERDTreeMirror`，在当前标签页镜像已有树

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `NERDTreeMirror`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:NERDTreeMirror
```

树显示磁盘目录；Enter 打开文件，Ctrl+W 切回源码。VCS 变体寻找版本库根，不提供 Git 状态分析；书签需事先保存。

### 14.60 `:NERDTreeRefreshRoot`

它属于 **NERDTree 文件树插件** 的功能。

**作用：**`:NERDTreeRefreshRoot`，重新读取根目录

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `NERDTreeRefreshRoot`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:NERDTreeRefreshRoot
```

树显示磁盘目录；Enter 打开文件，Ctrl+W 切回源码。VCS 变体寻找版本库根，不提供 Git 状态分析；书签需事先保存。

### 14.61 `:NERDTreeVCS`

它属于 **NERDTree 文件树插件** 的功能。

**作用：**`:NERDTreeVCS [目录]`，向父目录寻找 .git/.svn/.hg 等标记，以版本库根目录打开文件树；不是显示 Git 状态的插件，未验证

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `NERDTreeVCS`：命令名，大小写必须与上文相同。
- 允许省略参数或提供一个参数；示例采用下述形式，其他形式见第 11 节。
- `.`：当前工作目录，先用 `:pwd` 确认所在位置。

使用示例：

```vim
:NERDTreeVCS .
```

树显示磁盘目录；Enter 打开文件，Ctrl+W 切回源码。VCS 变体寻找版本库根，不提供 Git 状态分析；书签需事先保存。

### 14.62 `:NERDTreeToggleVCS`

它属于 **NERDTree 文件树插件** 的功能。

**作用：**`:NERDTreeToggleVCS [目录]`，切换以上以版本库根目录为根的树，未验证

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `NERDTreeToggleVCS`：命令名，大小写必须与上文相同。
- 允许省略参数或提供一个参数；示例采用下述形式，其他形式见第 11 节。
- `.`：当前工作目录，先用 `:pwd` 确认所在位置。

使用示例：

```vim
:NERDTreeToggleVCS .
```

树显示磁盘目录；Enter 打开文件，Ctrl+W 切回源码。VCS 变体寻找版本库根，不提供 Git 状态分析；书签需事先保存。

### 14.63 `:NoMatchParen`

它属于 **Vim 自带 matchparen 括号高亮** 的功能。

**作用：**`:NoMatchParen`，关闭 Vim 内置的光标附近配对括号高亮；与 Rainbow 独立

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `NoMatchParen`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:NoMatchParen
```

执行后按上述用途检查结果；窗口命令观察窗口和焦点，状态命令检查是否启停，文本处理命令核实实际变化。

### 14.64 `:Plugin`

它属于 **Vundle 插件管理（联网操作需 Git）** 的功能。

**作用：**配置中写 `Plugin '作者/仓库'` 声明插件；要在 Vundle 初始化之后

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `Plugin`：命令名，大小写必须与上文相同。
- '作者/官方仓库'：Vundle 声明的仓库标识，必须替换成真实且核验过的仓库。

使用示例：

```vim
" 这是配置声明示例，写在 Vundle 初始化之后；此声明不会自行完成安装。
Plugin '作者/官方仓库'
```

列表/帮助命令用于检查；安装、更新和搜索可能联网；清理会删除目录。历史源是否有效未验证，修改前保留本地备份。

### 14.65 `:Bundle`

它属于 **Vundle 插件管理（联网操作需 Git）** 的功能。

**作用：**`Bundle '作者/仓库'`，Plugin 的旧声明入口

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `Bundle`：命令名，大小写必须与上文相同。
- '作者/官方仓库'：旧版 Bundle 声明格式，作用同 Plugin。

使用示例：

```vim
" 这是配置声明示例，写在 Vundle 初始化之后；此声明不会自行完成安装。
Bundle '作者/官方仓库'
```

列表/帮助命令用于检查；安装、更新和搜索可能联网；清理会删除目录。历史源是否有效未验证，修改前保留本地备份。

### 14.66 `:PluginInstall`

它属于 **Vundle 插件管理（联网操作需 Git）** 的功能。

**作用：**`:PluginInstall [插件名]`，安装全部/指定声明；`!` 执行更新路径

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `PluginInstall`：命令名，大小写必须与上文相同。
- 允许省略参数或提供一个参数；示例采用下述形式，其他形式见第 11 节。

使用示例：

```vim
:PluginInstall
```

列表/帮助命令用于检查；安装、更新和搜索可能联网；清理会删除目录。历史源是否有效未验证，修改前保留本地备份。

### 14.67 `:BundleInstall`

它属于 **Vundle 插件管理（联网操作需 Git）** 的功能。

**作用：**`:BundleInstall [插件名]`，同 PluginInstall；支持 `!`

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `BundleInstall`：命令名，大小写必须与上文相同。
- 允许省略参数或提供一个参数；示例采用下述形式，其他形式见第 11 节。

使用示例：

```vim
:BundleInstall
```

列表/帮助命令用于检查；安装、更新和搜索可能联网；清理会删除目录。历史源是否有效未验证，修改前保留本地备份。

### 14.68 `:VundleInstall`

它属于 **Vundle 插件管理（联网操作需 Git）** 的功能。

**作用：**`:VundleInstall [插件名]`，同 PluginInstall；支持 `!`

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `VundleInstall`：命令名，大小写必须与上文相同。
- 允许省略参数或提供一个参数；示例采用下述形式，其他形式见第 11 节。

使用示例：

```vim
:VundleInstall
```

列表/帮助命令用于检查；安装、更新和搜索可能联网；清理会删除目录。历史源是否有效未验证，修改前保留本地备份。

### 14.69 `:PluginUpdate`

它属于 **Vundle 插件管理（联网操作需 Git）** 的功能。

**作用：**`:PluginUpdate`，等价于 PluginInstall!，联网更新

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `PluginUpdate`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:PluginUpdate
```

列表/帮助命令用于检查；安装、更新和搜索可能联网；清理会删除目录。历史源是否有效未验证，修改前保留本地备份。

### 14.70 `:BundleUpdate`

它属于 **Vundle 插件管理（联网操作需 Git）** 的功能。

**作用：**`:BundleUpdate`，同 PluginUpdate

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `BundleUpdate`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:BundleUpdate
```

列表/帮助命令用于检查；安装、更新和搜索可能联网；清理会删除目录。历史源是否有效未验证，修改前保留本地备份。

### 14.71 `:VundleUpdate`

它属于 **Vundle 插件管理（联网操作需 Git）** 的功能。

**作用：**`:VundleUpdate`，同 PluginUpdate

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `VundleUpdate`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:VundleUpdate
```

列表/帮助命令用于检查；安装、更新和搜索可能联网；清理会删除目录。历史源是否有效未验证，修改前保留本地备份。

### 14.72 `:PluginList`

它属于 **Vundle 插件管理（联网操作需 Git）** 的功能。

**作用：**`:PluginList`，列出声明插件；`!` 列表行为按旧版本实现

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `PluginList`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:PluginList
```

列表/帮助命令用于检查；安装、更新和搜索可能联网；清理会删除目录。历史源是否有效未验证，修改前保留本地备份。

### 14.73 `:BundleList`

它属于 **Vundle 插件管理（联网操作需 Git）** 的功能。

**作用：**`:BundleList`，同 PluginList；支持 `!`

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `BundleList`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:BundleList
```

列表/帮助命令用于检查；安装、更新和搜索可能联网；清理会删除目录。历史源是否有效未验证，修改前保留本地备份。

### 14.74 `:PluginSearch`

它属于 **Vundle 插件管理（联网操作需 Git）** 的功能。

**作用：**`:PluginSearch [关键词]`，搜索旧脚本源；`!` 强制刷新索引；源可能失效

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `PluginSearch`：命令名，大小写必须与上文相同。
- 允许省略参数或提供一个参数；示例采用下述形式，其他形式见第 11 节。

使用示例：

```vim
:PluginSearch
```

列表/帮助命令用于检查；安装、更新和搜索可能联网；清理会删除目录。历史源是否有效未验证，修改前保留本地备份。

### 14.75 `:BundleSearch`

它属于 **Vundle 插件管理（联网操作需 Git）** 的功能。

**作用：**`:BundleSearch [关键词]`，同 PluginSearch

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `BundleSearch`：命令名，大小写必须与上文相同。
- 允许省略参数或提供一个参数；示例采用下述形式，其他形式见第 11 节。

使用示例：

```vim
:BundleSearch
```

列表/帮助命令用于检查；安装、更新和搜索可能联网；清理会删除目录。历史源是否有效未验证，修改前保留本地备份。

### 14.76 `:VundleSearch`

它属于 **Vundle 插件管理（联网操作需 Git）** 的功能。

**作用：**`:VundleSearch [关键词]`，同 PluginSearch

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `VundleSearch`：命令名，大小写必须与上文相同。
- 允许省略参数或提供一个参数；示例采用下述形式，其他形式见第 11 节。

使用示例：

```vim
:VundleSearch
```

列表/帮助命令用于检查；安装、更新和搜索可能联网；清理会删除目录。历史源是否有效未验证，修改前保留本地备份。

### 14.77 `:PluginClean`

它属于 **Vundle 插件管理（联网操作需 Git）** 的功能。

**作用：**`:PluginClean`，检查并提示清理未声明插件；`:PluginClean!` 跳过交互，会删除目录，先备份

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `PluginClean`：命令名，大小写必须与上文相同。
- 允许省略参数或提供一个参数；示例采用下述形式，其他形式见第 11 节。

使用示例：

```vim
:PluginClean
```

列表/帮助命令用于检查；安装、更新和搜索可能联网；清理会删除目录。历史源是否有效未验证，修改前保留本地备份。

### 14.78 `:BundleClean`

它属于 **Vundle 插件管理（联网操作需 Git）** 的功能。

**作用：**`:BundleClean`，同 PluginClean；`!` 同样有删除风险

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `BundleClean`：命令名，大小写必须与上文相同。
- 允许省略参数或提供一个参数；示例采用下述形式，其他形式见第 11 节。

使用示例：

```vim
:BundleClean
```

列表/帮助命令用于检查；安装、更新和搜索可能联网；清理会删除目录。历史源是否有效未验证，修改前保留本地备份。

### 14.79 `:VundleClean`

它属于 **Vundle 插件管理（联网操作需 Git）** 的功能。

**作用：**`:VundleClean`，同 PluginClean；`!` 同样有删除风险

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `VundleClean`：命令名，大小写必须与上文相同。
- 允许省略参数或提供一个参数；示例采用下述形式，其他形式见第 11 节。

使用示例：

```vim
:VundleClean
```

列表/帮助命令用于检查；安装、更新和搜索可能联网；清理会删除目录。历史源是否有效未验证，修改前保留本地备份。

### 14.80 `:PluginDocs`

它属于 **Vundle 插件管理（联网操作需 Git）** 的功能。

**作用：**`:PluginDocs`，生成声明插件的帮助标签

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `PluginDocs`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:PluginDocs
```

列表/帮助命令用于检查；安装、更新和搜索可能联网；清理会删除目录。历史源是否有效未验证，修改前保留本地备份。

### 14.81 `:BundleDocs`

它属于 **Vundle 插件管理（联网操作需 Git）** 的功能。

**作用：**`:BundleDocs`，同 PluginDocs

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `BundleDocs`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:BundleDocs
```

列表/帮助命令用于检查；安装、更新和搜索可能联网；清理会删除目录。历史源是否有效未验证，修改前保留本地备份。

### 14.82 `:VundleDocs`

它属于 **Vundle 插件管理（联网操作需 Git）** 的功能。

**作用：**`:VundleDocs`，同 PluginDocs

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `VundleDocs`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:VundleDocs
```

列表/帮助命令用于检查；安装、更新和搜索可能联网；清理会删除目录。历史源是否有效未验证，修改前保留本地备份。

### 14.83 `:GetLatestVimScripts`

它属于 **Vim 自带 getscript 脚本更新器** 的功能。

**作用：**`:GetLatestVimScripts`，Vim 自带旧脚本下载器，根据 GetLatestVimScripts 数据记录查更新，不是 Vundle

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `GetLatestVimScripts`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:GetLatestVimScripts
```

列表/帮助命令用于检查；安装、更新和搜索可能联网；清理会删除目录。历史源是否有效未验证，修改前保留本地备份。

### 14.84 `:GetScripts`

它属于 **Vim 自带 getscript 脚本更新器** 的功能。

**作用：**`:GetScripts`，同 GetLatestVimScripts

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `GetScripts`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:GetScripts
```

列表/帮助命令用于检查；安装、更新和搜索可能联网；清理会删除目录。历史源是否有效未验证，修改前保留本地备份。

### 14.85 `:Explore`

它属于 **Vim 自带 netrw（远程访问需传输工具）** 的功能。

**作用：**`:Explore [目录]`，当前窗口浏览目录，必要时按插件规则分屏

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `Explore`：命令名，大小写必须与上文相同。
- 可接收多个参数；省略参数时的行为和适用场景见下文。
- `.`：当前工作目录，先用 `:pwd` 确认所在位置。

使用示例：

```vim
:Explore .
```

本地目录命令检查浏览列表，远程命令依赖传输工具和权限。Nwrite 会写远程文件，Nsource 会执行脚本，不要把它们当成纯浏览操作。

### 14.86 `:Sexplore`

它属于 **Vim 自带 netrw（远程访问需传输工具）** 的功能。

**作用：**`:Sexplore [目录]`，水平分屏浏览；`!` 改变分屏方向行为

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `Sexplore`：命令名，大小写必须与上文相同。
- 可接收多个参数；省略参数时的行为和适用场景见下文。
- `.`：当前工作目录，先用 `:pwd` 确认所在位置。

使用示例：

```vim
:Sexplore .
```

本地目录命令检查浏览列表，远程命令依赖传输工具和权限。Nwrite 会写远程文件，Nsource 会执行脚本，不要把它们当成纯浏览操作。

### 14.87 `:Hexplore`

它属于 **Vim 自带 netrw（远程访问需传输工具）** 的功能。

**作用：**`:Hexplore [目录]`，水平布局的目录浏览变体；分屏位置见 `:help :Hexplore`

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `Hexplore`：命令名，大小写必须与上文相同。
- 可接收多个参数；省略参数时的行为和适用场景见下文。
- `.`：当前工作目录，先用 `:pwd` 确认所在位置。

使用示例：

```vim
:Hexplore .
```

本地目录命令检查浏览列表，远程命令依赖传输工具和权限。Nwrite 会写远程文件，Nsource 会执行脚本，不要把它们当成纯浏览操作。

### 14.88 `:Vexplore`

它属于 **Vim 自带 netrw（远程访问需传输工具）** 的功能。

**作用：**`:Vexplore [目录]`，垂直分屏浏览

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `Vexplore`：命令名，大小写必须与上文相同。
- 可接收多个参数；省略参数时的行为和适用场景见下文。
- `.`：当前工作目录，先用 `:pwd` 确认所在位置。

使用示例：

```vim
:Vexplore .
```

本地目录命令检查浏览列表，远程命令依赖传输工具和权限。Nwrite 会写远程文件，Nsource 会执行脚本，不要把它们当成纯浏览操作。

### 14.89 `:Texplore`

它属于 **Vim 自带 netrw（远程访问需传输工具）** 的功能。

**作用：**`:Texplore [目录]`，新标签页浏览

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `Texplore`：命令名，大小写必须与上文相同。
- 可接收多个参数；省略参数时的行为和适用场景见下文。
- `.`：当前工作目录，先用 `:pwd` 确认所在位置。

使用示例：

```vim
:Texplore .
```

本地目录命令检查浏览列表，远程命令依赖传输工具和权限。Nwrite 会写远程文件，Nsource 会执行脚本，不要把它们当成纯浏览操作。

### 14.90 `:Lexplore`

它属于 **Vim 自带 netrw（远程访问需传输工具）** 的功能。

**作用：**`:Lexplore [目录]`，左侧目录侧栏，`!` 使用右侧

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `Lexplore`：命令名，大小写必须与上文相同。
- 可接收多个参数；省略参数时的行为和适用场景见下文。
- `.`：当前工作目录，先用 `:pwd` 确认所在位置。

使用示例：

```vim
:Lexplore .
```

本地目录命令检查浏览列表，远程命令依赖传输工具和权限。Nwrite 会写远程文件，Nsource 会执行脚本，不要把它们当成纯浏览操作。

### 14.91 `:Nexplore`

它属于 **Vim 自带 netrw（远程访问需传输工具）** 的功能。

**作用：**`:Nexplore`，向下一匹配文件导航，用于 Explore 的搜索匹配结果

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `Nexplore`：命令名，大小写必须与上文相同。
- 可接收多个参数；省略参数时的行为和适用场景见下文。

使用示例：

```vim
" 先在 netrw Explore 场景产生文件搜索匹配结果。
:Nexplore
```

本地目录命令检查浏览列表，远程命令依赖传输工具和权限。Nwrite 会写远程文件，Nsource 会执行脚本，不要把它们当成纯浏览操作。

### 14.92 `:Pexplore`

它属于 **Vim 自带 netrw（远程访问需传输工具）** 的功能。

**作用：**`:Pexplore`，向上一匹配文件导航

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `Pexplore`：命令名，大小写必须与上文相同。
- 可接收多个参数；省略参数时的行为和适用场景见下文。

使用示例：

```vim
" 先在 netrw Explore 场景产生文件搜索匹配结果。
:Pexplore
```

本地目录命令检查浏览列表，远程命令依赖传输工具和权限。Nwrite 会写远程文件，Nsource 会执行脚本，不要把它们当成纯浏览操作。

### 14.93 `:Ntree`

它属于 **Vim 自带 netrw（远程访问需传输工具）** 的功能。

**作用：**`:Ntree [目录]`，设置 netrw 树状列表顶层目录，需 netrw 场景

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `Ntree`：命令名，大小写必须与上文相同。
- 允许省略参数或提供一个参数；示例采用下述形式，其他形式见第 11 节。
- `.`：当前工作目录，先用 `:pwd` 确认所在位置。

使用示例：

```vim
:Ntree .
```

本地目录命令检查浏览列表，远程命令依赖传输工具和权限。Nwrite 会写远程文件，Nsource 会执行脚本，不要把它们当成纯浏览操作。

### 14.94 `:Nread`

它属于 **Vim 自带 netrw（远程访问需传输工具）** 的功能。

**作用：**`:Nread scp://用户@主机/路径/file.v`，读远程文件，依赖 scp 等传输工具；也可用 `:e URL`

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `Nread`：命令名，大小写必须与上文相同。
- 可接收多个参数；省略参数时的行为和适用场景见下文。
- `scp://user@host/path/...`：远程传输地址；替换用户名、主机和路径，需 SSH/scp 环境与权限。

使用示例：

```vim
" 先准备真实连接及权限；远程写入或执行脚本前核实目标与内容。
:Nread scp://user@host/path/file.v
```

本地目录命令检查浏览列表，远程命令依赖传输工具和权限。Nwrite 会写远程文件，Nsource 会执行脚本，不要把它们当成纯浏览操作。

### 14.95 `:Nwrite`

它属于 **Vim 自带 netrw（远程访问需传输工具）** 的功能。

**作用：**`:Nwrite scp://用户@主机/路径/file.v`，把当前缓冲区写到远程位置；明确目标后使用

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `Nwrite`：命令名，大小写必须与上文相同。
- 可接收多个参数；省略参数时的行为和适用场景见下文。
- `scp://user@host/path/...`：远程传输地址；替换用户名、主机和路径，需 SSH/scp 环境与权限。

使用示例：

```vim
" 先准备真实连接及权限；远程写入或执行脚本前核实目标与内容。
:Nwrite scp://user@host/path/file.v
```

本地目录命令检查浏览列表，远程命令依赖传输工具和权限。Nwrite 会写远程文件，Nsource 会执行脚本，不要把它们当成纯浏览操作。

### 14.96 `:Nsource`

它属于 **Vim 自带 netrw（远程访问需传输工具）** 的功能。

**作用：**`:Nsource URL`，下载并执行远程 Vim 脚本；仅对可信且已审阅脚本使用

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `Nsource`：命令名，大小写必须与上文相同。
- 可接收多个参数；省略参数时的行为和适用场景见下文。
- `scp://user@host/path/...`：远程传输地址；替换用户名、主机和路径，需 SSH/scp 环境与权限。

使用示例：

```vim
" 先准备真实连接及权限；远程写入或执行脚本前核实目标与内容。
:Nsource scp://user@host/path/trusted.vim
```

本地目录命令检查浏览列表，远程命令依赖传输工具和权限。Nwrite 会写远程文件，Nsource 会执行脚本，不要把它们当成纯浏览操作。

### 14.97 `:NetUserPass`

它属于 **Vim 自带 netrw（远程访问需传输工具）** 的功能。

**作用：**`:NetUserPass` 按插件交互维护连接凭据；支持用户名/密码参数但不建议把密码直接打入可留历史的命令行

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `NetUserPass`：命令名，大小写必须与上文相同。
- 可接收多个参数；省略参数时的行为和适用场景见下文。

使用示例：

```vim
" 先准备真实连接及权限；远程写入或执行脚本前核实目标与内容。
:NetUserPass
```

本地目录命令检查浏览列表，远程命令依赖传输工具和权限。Nwrite 会写远程文件，Nsource 会执行脚本，不要把它们当成纯浏览操作。

### 14.98 `:GLVS`

它属于 **Vim 自带 getscript 脚本更新器** 的功能。

**作用：**`:GLVS`，旧脚本更新器别名，见上一组

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `GLVS`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:GLVS
```

列表/帮助命令用于检查；安装、更新和搜索可能联网；清理会删除目录。历史源是否有效未验证，修改前保留本地备份。

### 14.99 `:DoMatchParen`

它属于 **Vim 自带 matchparen 括号高亮** 的功能。

**作用：**`:DoMatchParen`，重新启用内置匹配括号高亮

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `DoMatchParen`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:DoMatchParen
```

执行后按上述用途检查结果；窗口命令观察窗口和焦点，状态命令检查是否启停，文本处理命令核实实际变化。

### 14.100 `:MatchDebug`

它属于 **Vim 自带 matchit 结构匹配** 的功能。

**作用：**`:MatchDebug`，诊断 matchit 的成对结构匹配，通常先设置相应文件类型

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `MatchDebug`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:MatchDebug
```

执行后按上述用途检查结果；窗口命令观察窗口和焦点，状态命令检查是否启停，文本处理命令核实实际变化。

### 14.101 `:LogiPat`

它属于 **Vim 自带 LogiPat 逻辑搜索** 的功能。

**作用：**`:LogiPat "clk"&!"reset"`，搜索包含 clk 且不含 reset 的行；引号内为正则，支持 !、&、或运算及括号

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `LogiPat`：命令名，大小写必须与上文相同。
- `"clk"`：需要匹配的正则模式。
- `&`：逻辑与；`!`：逻辑非；`"reset"`：被排除模式。

使用示例：

```vim
:LogiPat "clk"&!"reset"
```

搜索命令移动到匹配处，n 可继续；LPE 输出正则而不跳转。标志影响后续搜索，LPR 的旧接口局限见第 11 节。

### 14.102 `:LP`

它属于 **Vim 自带 LogiPat 逻辑搜索** 的功能。

**作用：**`:LP "clk"&"enable"`，LogiPat 别名

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `LP`：命令名，大小写必须与上文相同。
- 两个带引号的模式分别匹配 clk 与 enable。
- `&` 表示两种条件同时成立。

使用示例：

```vim
:LP "clk"&"enable"
```

搜索命令移动到匹配处，n 可继续；LPE 输出正则而不跳转。标志影响后续搜索，LPR 的旧接口局限见第 11 节。

### 14.103 `:LPR`

它属于 **Vim 自带 LogiPat 逻辑搜索** 的功能。

**作用：**`:LPR "clk"`，旧接口传入额外 r 参数，但本机实现未读取该位置，不能当作可靠的反向搜索；反向用 LogiPatFlags b

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `LPR`：命令名，大小写必须与上文相同。
- 可接收多个参数；省略参数时的行为和适用场景见下文。

使用示例：

```vim
:LPR "clk"
```

搜索命令移动到匹配处，n 可继续；LPE 输出正则而不跳转。标志影响后续搜索，LPR 的旧接口局限见第 11 节。

### 14.104 `:LPE`

它属于 **Vim 自带 LogiPat 逻辑搜索** 的功能。

**作用：**`:LPE "clk"&!"reset"`，显示转换后的 Vim 正则，不直接搜索

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `LPE`：命令名，大小写必须与上文相同。
- 表达式格式同 LogiPat。
- 此命令输出转换后的正则，不执行定位搜索。

使用示例：

```vim
:LPE "clk"&!"reset"
```

搜索命令移动到匹配处，n 可继续；LPE 输出正则而不跳转。标志影响后续搜索，LPR 的旧接口局限见第 11 节。

### 14.105 `:LogiPatFlags`

它属于 **Vim 自带 LogiPat 逻辑搜索** 的功能。

**作用：**`:LogiPatFlags b`，设置 search() 标志，例如 b 反向；完整参数见 `:help search()`

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `LogiPatFlags`：命令名，大小写必须与上文相同。
- `b` 是 Vim search() 的反向查找标志；它影响后续 LogiPat 调用。

使用示例：

```vim
:LogiPatFlags b
```

搜索命令移动到匹配处，n 可继续；LPE 输出正则而不跳转。标志影响后续搜索，LPR 的旧接口局限见第 11 节。

### 14.106 `:LPF`

它属于 **Vim 自带 LogiPat 逻辑搜索** 的功能。

**作用：**`:LPF b`，同 LogiPatFlags；需要至少一个参数

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `LPF`：命令名，大小写必须与上文相同。
- `b` 是反向查找标志；LPF 是 LogiPatFlags 的别名。

使用示例：

```vim
:LPF b
```

搜索命令移动到匹配处，n 可继续；LPE 输出正则而不跳转。标志影响后续搜索，LPR 的旧接口局限见第 11 节。

### 14.107 `:Launch`

它属于 **Vim 自带 openPlugin + Windows 启动程序** 的功能。

**作用：**`:Launch notepad.exe`，用系统方式启动一个程序，必需一个参数；依赖程序存在

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `Launch`：命令名，大小写必须与上文相同。
- `notepad.exe`：要启动的程序名，需系统可找到。

使用示例：

```vim
:Launch notepad.exe
```

执行后按上述用途检查结果；窗口命令观察窗口和焦点，状态命令检查是否启停，文本处理命令核实实际变化。

### 14.108 `:Open`

它属于 **Vim 自带 openPlugin + Windows 文件关联** 的功能。

**作用：**`:Open 文件路径`，使用系统关联应用打开文件/URL；不是在 Vim 内编辑，文件名含空格应正确转义

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `Open`：命令名，大小写必须与上文相同。
- `code.html`：已存在的文件路径；由 Windows 默认关联应用打开。

使用示例：

```vim
:Open code.html
```

执行后按上述用途检查结果；窗口命令观察窗口和焦点，状态命令检查是否启停，文本处理命令核实实际变化。

### 14.109 `:URLOpen`

它属于 **Vim 自带 openPlugin + Windows URL 关联** 的功能。

**作用：**`:URLOpen https://example.com`，使用系统关联打开 URL，不进行文件补全

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `URLOpen`：命令名，大小写必须与上文相同。
- `https://example.com`：目标 URL，按需替换为实际地址。

使用示例：

```vim
:URLOpen https://example.com
```

执行后按上述用途检查结果；窗口命令观察窗口和焦点，状态命令检查是否启停，文本处理命令核实实际变化。

### 14.110 `:Tutor`

它属于 **Vim 自带 tutor 教程** 的功能。

**作用：**`:Tutor`，打开交互式教程；可选课程名通过 Tab 补全

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `Tutor`：命令名，大小写必须与上文相同。
- 允许省略参数或提供一个参数；示例采用下述形式，其他形式见第 11 节。

使用示例：

```vim
:Tutor
```

执行后按上述用途检查结果；窗口命令观察窗口和焦点，状态命令检查是否启停，文本处理命令核实实际变化。

### 14.111 `:MANPAGER`

它属于 **Vim 自带 manpager（需外部 man）** 的功能。

**作用：**`:MANPAGER`，把由 man 传入的内容作为帮助页显示；Windows 默认未必有 man 工具

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `MANPAGER`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
" 仅在由 man 传入内容的阅读缓冲区中使用。
:MANPAGER
```

执行后按上述用途检查结果；窗口命令观察窗口和焦点，状态命令检查是否启停，文本处理命令核实实际变化。

### 14.112 `:MatchEnable`

它属于 **Vim 自带 matchit 结构匹配** 的功能。

**作用：**`:MatchEnable`，启用 matchit 扩展的结构配对能力，支持的结构由文件类型决定

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `MatchEnable`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:MatchEnable
```

执行后按上述用途检查结果；窗口命令观察窗口和焦点，状态命令检查是否启停，文本处理命令核实实际变化。

### 14.113 `:MatchDisable`

它属于 **Vim 自带 matchit 结构匹配** 的功能。

**作用：**`:MatchDisable`，关闭上述扩展

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `MatchDisable`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
:MatchDisable
```

执行后按上述用途检查结果；窗口命令观察窗口和焦点，状态命令检查是否启停，文本处理命令核实实际变化。

### 14.114 `:TOhtml`

它属于 **Vim 自带 tohtml HTML 导出** 的功能。

**作用：**`:%TOhtml`，把整个缓冲区带语法颜色导出为 HTML 缓冲区；用 `:w 文件.html` 保存；也可限定范围

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `TOhtml`：命令名，大小写必须与上文相同。
- `%`：整个文件范围；也可使用 10,20 指定行。

使用示例：

```vim
:%TOhtml
:w code.html
```

执行后按上述用途检查结果；窗口命令观察窗口和焦点，状态命令检查是否启停，文本处理命令核实实际变化。

### 14.115 `:MkVimball`

它属于 **Vim 自带 vimball 打包** 的功能。

**作用：**在临时缓冲区逐行列出待打包的相对文件路径，选择这些行后 `:'<,'>MkVimball 包名`，生成 Vimball；`!` 覆盖现有包

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `MkVimball`：命令名，大小写必须与上文相同。
- `1,2`：当前临时缓冲区里存放相对文件路径的两行。
- `demo`：输出 Vimball 包的名字。

使用示例：

```vim
" 先按第 11 节准备打包清单、可信归档或安装记录；涉及磁盘写入。
:1,2MkVimball demo
```

执行后按上述用途检查结果；窗口命令观察窗口和焦点，状态命令检查是否启停，文本处理命令核实实际变化。

### 14.116 `:UseVimball`

它属于 **Vim 自带 vimball 安装** 的功能。

**作用：**打开可信 .vba 文件后 `:UseVimball [目标目录]`，解包安装，会写入文件；可先 VimballList 审阅

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `UseVimball`：命令名，大小写必须与上文相同。
- 允许省略参数或提供一个参数；示例采用下述形式，其他形式见第 11 节。

使用示例：

```vim
" 先按第 11 节准备打包清单、可信归档或安装记录；涉及磁盘写入。
:UseVimball
```

执行后按上述用途检查结果；窗口命令观察窗口和焦点，状态命令检查是否启停，文本处理命令核实实际变化。

### 14.117 `:VimballList`

它属于 **Vim 自带 vimball 列表** 的功能。

**作用：**打开 .vba 后 `:VimballList`，列出内容，不安装

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `VimballList`：命令名，大小写必须与上文相同。
- 此命令不接收参数，直接执行。

使用示例：

```vim
" 先按第 11 节准备打包清单、可信归档或安装记录；涉及磁盘写入。
:VimballList
```

执行后按上述用途检查结果；窗口命令观察窗口和焦点，状态命令检查是否启停，文本处理命令核实实际变化。

### 14.118 `:RmVimball`

它属于 **Vim 自带 vimball 卸载** 的功能。

**作用：**`:RmVimball [包名] [目录]`，按 Vimball 安装记录移除文件，可能删除组件，使用前备份并看 `:help :RmVimball`

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `RmVimball`：命令名，大小写必须与上文相同。
- `demo`：先前由 Vimball 安装并登记的包名；按安装记录删除文件。

使用示例：

```vim
" 先按第 11 节准备打包清单、可信归档或安装记录；涉及磁盘写入。
:RmVimball demo
```

执行后按上述用途检查结果；窗口命令观察窗口和焦点，状态命令检查是否启停，文本处理命令核实实际变化。

### 14.119 `:Vimuntar`

它属于 **Vim 自带 tar 插件 + 外部 tar/解压工具** 的功能。

**作用：**打开 tar 归档后 `:Vimuntar [目标目录]`，将当前归档安装/解包到用户运行目录或指定目标；参数是目标目录而非归档名，需要外部 tar/解压工具，会写入文件

各部分含义：

- `:`：进入 Vim 命令行；放在配置文件中时通常省略。
- `Vimuntar`：命令名，大小写必须与上文相同。
- 允许省略参数或提供一个参数；示例采用下述形式，其他形式见第 11 节。

使用示例：

```vim
" 先按第 11 节准备打包清单、可信归档或安装记录；涉及磁盘写入。
:Vimuntar
```

执行后按上述用途检查结果；窗口命令观察窗口和焦点，状态命令检查是否启停，文本处理命令核实实际变化。

## 15. 按图片形式整理：常用内置命令操作卡

下列卡片对应第 12 节速查表，每张卡包含同一内置能力的全名/缩写。参数中的文件名、行号和文本均可更换。完整模式键位仍见官方索引导航。

### 15.1 `:edit` / `:e`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:e rtl/top.v` 打开文件；`:e!` 重读并放弃未保存修改

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:edit` / `:e`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `rtl/top.v`：示例文件或目录路径，须换成实际目标；按命令用途决定读取、写入或切换目录。

使用示例：

```vim
:e rtl/top.v
:e!
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.2 `:write` / `:w`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:w` 保存当前文件；`:w copy.v` 写到另一个路径；`:10,20w slice.v` 保存部分行

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:write` / `:w`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:w
:w copy.v
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.3 `:wall` / `:wa`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**保存所有修改过且可写的缓冲区，失败项仍需处理

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:wall` / `:wa`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:wall
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.4 `:saveas`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:saveas new_name.v` 另存并切换当前文件名

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:saveas`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `new_name.v`：示例文件或目录路径，须换成实际目标；按命令用途决定读取、写入或切换目录。

使用示例：

```vim
:saveas new_name.v
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.5 `:quit` / `:q`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**关闭当前窗口；`:q!` 放弃该窗口所需的修改检查，其他窗口/缓冲区仍可能存在

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:quit` / `:q`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- 示例中的 `!`：含义取决于具体命令；本卡“作用和参数”说明其效果，不应一律理解为强制。

使用示例：

```vim
:q
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.6 `:qall` / `:qa`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**退出全部窗口；`:qa!` 会丢弃未保存内容

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:qall` / `:qa`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- 示例中的 `!`：含义取决于具体命令；本卡“作用和参数”说明其效果，不应一律理解为强制。

使用示例：

```vim
:qa
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.7 `:wq` / `:x`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**写入并退出；x 只在需要时写入，wq 明确执行写入

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:wq` / `:x`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:wq
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.8 `:read` / `:r`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:r template.v` 在当前行下插入文件；`:r !ctags --version` 插入程序输出

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:read` / `:r`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `template.v`：示例文件或目录路径，须换成实际目标；按命令用途决定读取、写入或切换目录。

使用示例：

```vim
:r template.v
:r !ctags --version
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.9 `:file` / `:f`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**显示当前文件信息；`:f 新名` 只改变缓冲区文件名，不立刻移动磁盘文件

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:file` / `:f`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `新名`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:f 新名
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.10 `:pwd`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**显示当前工作目录

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:pwd`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:pwd
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.11 `:cd`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:cd D:/Projects/rtl_demo` 设置全局工作目录

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:cd`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `D:/Projects/rtl_demo`：示例文件或目录路径，须换成实际目标；按命令用途决定读取、写入或切换目录。

使用示例：

```vim
:cd D:/Projects/rtl_demo
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.12 `:lcd`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:lcd 目录` 设置当前窗口的局部目录

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:lcd`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `目录`：示例文件或目录路径，须换成实际目标；按命令用途决定读取、写入或切换目录。

使用示例：

```vim
:lcd 目录
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.13 `:tcd`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:tcd 目录` 设置当前标签页目录

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:tcd`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `目录`：示例文件或目录路径，须换成实际目标；按命令用途决定读取、写入或切换目录。

使用示例：

```vim
:tcd 目录
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.14 `:ls` / `:buffers`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**列出缓冲区与状态、编号；不是目录文件列表

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:ls` / `:buffers`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:ls
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.15 `:buffer` / `:b`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:b 3` 按编号切换；`:b top` 按匹配名字切换

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:buffer` / `:b`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `3`：示例编号、名字或尺寸值，须根据当前窗口/缓冲区状态替换。

使用示例：

```vim
:b 3
:b top
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.16 `:bnext` / `:bn`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**下一个缓冲区

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:bnext` / `:bn`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:bnext
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.17 `:bprevious` / `:bp`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**上一个缓冲区

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:bprevious` / `:bp`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:bprevious
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.18 `:bdelete` / `:bd`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:bd 3` 删除缓冲区，不删除磁盘文件；`!` 可能丢弃修改

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:bdelete` / `:bd`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `3`：示例编号、名字或尺寸值，须根据当前窗口/缓冲区状态替换。

使用示例：

```vim
:bd 3
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.19 `:bwipeout` / `:bw`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**完全清除缓冲区及相关记录；并非磁盘删除

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:bwipeout` / `:bw`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:bwipeout
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.20 `:split` / `:sp`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:sp file.v` 水平分屏打开文件

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:split` / `:sp`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `file.v`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:sp file.v
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.21 `:vsplit` / `:vsp`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:vsp file.v` 垂直分屏打开文件

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:vsplit` / `:vsp`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `file.v`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:vsp file.v
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.22 `:close`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**关闭当前分屏

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:close`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:close
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.23 `:only`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**仅保留当前窗口，遇到未保存内容需处理

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:only`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:only
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.24 `:resize`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:resize 20` 设置窗口高度；`:vertical resize 80` 设置宽度

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:resize`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `20`：示例编号、名字或尺寸值，须根据当前窗口/缓冲区状态替换。

使用示例：

```vim
:resize 20
:vertical resize 80
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.25 `:tabnew`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:tabnew file.v` 新建标签页

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:tabnew`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `file.v`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:tabnew file.v
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.26 `:tabnext` / `:tabprevious`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**前后标签页；`:tabnext 2` 切到第二页

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:tabnext` / `:tabprevious`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `2`：示例编号、名字或尺寸值，须根据当前窗口/缓冲区状态替换。

使用示例：

```vim
:tabnext 2
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.27 `:tabclose`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**关闭当前标签页

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:tabclose`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:tabclose
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.28 `:args`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:args rtl/*.v` 设置文件参数列表

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:args`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `rtl/*.v`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:args rtl/*.v
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.29 `:next` / `:previous`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**参数列表前后文件，不同于 bn/bp 的缓冲区列表

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:next` / `:previous`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:next
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.30 `:argdo`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:argdo setlocal expandtab` 对参数列表执行命令；若批量修改要明确是否 update 保存

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:argdo`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `setlocal expandtab`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:argdo setlocal expandtab
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.31 `:bufdo` / `:windo` / `:tabdo`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**分别对列出缓冲区、窗口、标签页执行命令，如 `:windo set number`

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:bufdo` / `:windo` / `:tabdo`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `set number`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:windo set number
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.32 `:substitute` / `:s`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:%s/old/new/c` 逐项确认替换；本配置 gdefault 已开启，默认行内全替换，想用常规语义先 `:set nogdefault`

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:substitute` / `:s`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- 示例开头的 `%`：行范围，位于命令名之前；不是命令参数。

使用示例：

```vim
:%s/old/new/c
:set nogdefault
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.33 `:global` / `:g`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:g/^\/\//p` 打印注释行；`:g/^\s*$/d` 删除空行

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:global` / `:g`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:g/^\/\//p
:g/^\s*$/d
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.34 `:vglobal` / `:v`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:v/keep/d` 删除不匹配 keep 的行

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:vglobal` / `:v`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:v/keep/d
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.35 `:nohlsearch` / `:noh`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**清除当前搜索高亮，后续搜索会再次高亮

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:nohlsearch` / `:noh`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:nohlsearch
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.36 `:sort`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:10,30sort` 排序；`:10,30sort u` 去重后排序；会改变内容

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:sort`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- 示例开头的 `10,30`：行范围，位于命令名之前；不是命令参数。

使用示例：

```vim
:10,30sort
:10,30sort u
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.37 `:join` / `:j`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:10,12join` 合并行，按 join 默认规则加入空格；`join!` 不加空格

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:join` / `:j`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- 示例开头的 `10,12`：行范围，位于命令名之前；不是命令参数。

使用示例：

```vim
:10,12join
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.38 `:copy` / `:t`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:10,12copy 30` 把指定行复制到第 30 行之后

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:copy` / `:t`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- 示例开头的 `10,12`：行范围，位于命令名之前；不是命令参数。
- `30`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:10,12copy 30
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.39 `:move` / `:m`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:10,12move 30` 移动到第 30 行之后

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:move` / `:m`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- 示例开头的 `10,12`：行范围，位于命令名之前；不是命令参数。
- `30`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:10,12move 30
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.40 `:delete` / `:d`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:10,12delete` 删除范围；可用 u 撤销

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:delete` / `:d`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- 示例开头的 `10,12`：行范围，位于命令名之前；不是命令参数。

使用示例：

```vim
:10,12delete
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.41 `:yank` / `:y`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:10,12yank a` 把指定行复制到 a 寄存器

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:yank` / `:y`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- 示例开头的 `10,12`：行范围，位于命令名之前；不是命令参数。
- `a`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:10,12yank a
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.42 `:put`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:put a` 在当前行下插入 a 寄存器内容

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:put`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `a`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:put a
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.43 `:normal`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:10,20normal! I//` 给行首加 //；`!` 忽略映射，避免 cl 等插件冲突

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:normal`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- 示例开头的 `10,20`：行范围，位于命令名之前；不是命令参数。
- 示例中的 `!`：含义取决于具体命令；本卡“作用和参数”说明其效果，不应一律理解为强制。
- `I//`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:10,20normal! I//
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.44 `:undo` / `:redo`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**撤销/重做；普通模式 u/Ctrl+R 等价入口

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:undo` / `:redo`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:undo
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.45 `:earlier` / `:later`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:earlier 5m` 回到五分钟前撤销状态；`:later 5m` 向后移动

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:earlier` / `:later`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `5m`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:earlier 5m
:later 5m
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.46 `:undolist`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**显示撤销分支，不是操作日志的完整文本

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:undolist`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:undolist
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.47 `:registers` / `:reg`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:reg a +` 查看寄存器；可能显示剪贴板内容

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:registers` / `:reg`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `a +`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:reg a +
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.48 `:marks`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**查看已设置标记；`ma` 设置 a，`'a` 跳到标记行

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:marks`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:marks
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.49 `:jumps`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**查看跳转列表，用 Ctrl+O/Ctrl+I 前后导航

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:jumps`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:jumps
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.50 `:tag`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:tag fifo` 跳标签定义

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:tag`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `fifo`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:tag fifo
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.51 `:tselect`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:tselect fifo` 列出同名候选，输入编号回车

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:tselect`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `fifo`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:tselect fifo
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.52 `:tnext` / `:tprevious`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**同名标签候选前后切换

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:tnext` / `:tprevious`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:tnext
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.53 `:pop`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**返回标签栈上一位置，类似 Ctrl+T

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:pop`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:pop
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.54 `:tags`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**显示标签跳转栈

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:tags`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:tags
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.55 `:find`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:find fifo.v` 从 path 选项指定的目录查找文件；先 `:set path?` 确认

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:find`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `fifo.v`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:find fifo.v
:set path?
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.56 `:vimgrep`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:vimgrep /signal/j **/*.v` 搜文件，结果进 quickfix；j 避免自动跳第一项

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:vimgrep`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `/signal/j **/*.v`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:vimgrep /signal/j **/*.v
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.57 `:grep`

它属于 **Vim 内置接口 + 已配置外部构建/搜索工具** 的功能。

**作用和参数：**`:grep pattern 文件` 调用 grepprg 外部工具，需工具可用；与内置 vimgrep 不同

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:grep`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `pattern 文件`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:grep pattern 文件
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.58 `:copen` / `:cclose`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**打开/关闭 quickfix 结果窗口

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:copen` / `:cclose`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:copen
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.59 `:cnext` / `:cprevious`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**在 quickfix 条目之间跳转；简称 cn/cp

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:cnext` / `:cprevious`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:cnext
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.60 `:clist`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**在命令输出显示 quickfix 条目

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:clist`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:clist
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.61 `:make`

它属于 **Vim 内置接口 + 已配置外部构建/搜索工具** 的功能。

**作用和参数：**执行 makeprg 并解析错误到 quickfix；当前默认 g++，需要外部工具

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:make`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:make
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.62 `:lmake` / `:lopen`

它属于 **Vim 内置接口 + 已配置外部构建/搜索工具** 的功能。

**作用和参数：**构建并使用当前窗口的 location list；lopen 打开它

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:lmake` / `:lopen`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:lmake
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.63 `:terminal`

它属于 **Vim 内置终端 + 系统 shell** 的功能。

**作用和参数：**打开终端缓冲区；Ctrl+W N 进入终端普通模式，i 返回输入；退出运行程序用其自身命令

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:terminal`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:terminal
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.64 `:!`

它属于 **Vim 外部命令入口 + 指定外部工具** 的功能。

**作用和参数：**`:!ctags -R` 执行外部命令；`:10,20!sort` 用外部 sort 替换这些行，工具与语法依赖 Windows 环境

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:!`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- 示例中的 `!`：含义取决于具体命令；本卡“作用和参数”说明其效果，不应一律理解为强制。
- `-R`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:!ctags -R
:10,20!sort
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.65 `:diffsplit`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:vert diffsplit old.v` 分屏比较

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:diffsplit`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `diffsplit old.v`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:vert diffsplit old.v
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.66 `:diffthis` / `:diffoff`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**将当前窗口加入/移出 diff 模式；`diffoff!` 清除所有窗口 diff 状态

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:diffthis` / `:diffoff`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:diffthis
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.67 `:diffupdate`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**重新计算差异

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:diffupdate`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:diffupdate
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.68 `:diffget` / `:diffput`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**从其他版本取入/向其他版本推送当前差异；多窗口时可指定缓冲区编号，会修改文本

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:diffget` / `:diffput`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:diffget
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.69 `:set`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:set number` 启用、`:set nonumber` 关闭、`:set number?` 查询；`:set number!` 切换

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:set`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `number`：选项表达式；`no` 前缀关闭，`?` 查询，`=值` 赋值，末尾 `!` 切换布尔值。

使用示例：

```vim
:set number
:set nonumber
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.70 `:setlocal`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:setlocal sw=4` 只修改当前缓冲区/窗口选项

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:setlocal`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `sw=4`：选项表达式；`no` 前缀关闭，`?` 查询，`=值` 赋值，末尾 `!` 切换布尔值。

使用示例：

```vim
:setlocal sw=4
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.71 `:setglobal`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:setglobal sw=4` 修改全局默认，新缓冲区使用；当前局部值不一定变化

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:setglobal`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `sw=4`：选项表达式；`no` 前缀关闭，`?` 查询，`=值` 赋值，末尾 `!` 切换布尔值。

使用示例：

```vim
:setglobal sw=4
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.72 `:options`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**打开选项浏览窗口

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:options`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:options
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.73 `:colorscheme`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:colorscheme desert` 换主题，Tab 列出本机主题

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:colorscheme`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `desert`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:colorscheme desert
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.74 `:syntax`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:syntax on` 开启自动语法；`:syntax off` 关闭；`:syntax list` 查看规则

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:syntax`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `on`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:syntax on
:syntax off
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.75 `:filetype`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:filetype plugin indent on` 开启检测、语言插件与缩进；查询用 `:filetype`

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:filetype`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `plugin indent on`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:filetype plugin indent on
:filetype
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.76 `:source`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:source 脚本.vim` 执行本地脚本；主迁移配置不适宜反复 source，见第 8 节

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:source`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `脚本.vim`：示例文件或目录路径，须换成实际目标；按命令用途决定读取、写入或切换目录。

使用示例：

```vim
:source 脚本.vim
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.77 `:runtime`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:runtime plugin/某文件.vim` 按 runtimepath 找脚本；`runtime!` 对所有匹配执行

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:runtime`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `plugin/某文件.vim`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:runtime plugin/某文件.vim
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.78 `:let`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:let g:变量=值` 设置变量；插件选项需符合实际读取时机

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:let`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `g:变量=值`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:let g:变量=值
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.79 `:echo`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:echo $VIMRUNTIME` 或 `:echo executable('ctags')` 输出表达式

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:echo`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `$VIMRUNTIME`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:echo $VIMRUNTIME
:echo executable('ctags')
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.80 `:echomsg`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:echomsg '提示'` 输出并保留到 messages

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:echomsg`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `'提示'`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:echomsg '提示'
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.81 `:call`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:call SetColorColumn()` 调用函数；参数以该函数定义为准

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:call`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `SetColorColumn()`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:call SetColorColumn()
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.82 `:execute`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**把表达式拼成 Ex 命令执行，用于可变路径；见 Ctags shellescape 示例

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:execute`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:execute
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.83 `:command`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:command` 列出用户命令；`:command! Hello echo 'hello'` 定义简单命令

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:command`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:command
:command! Hello echo 'hello'
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.84 `:nmap` / `:imap` / `:xmap`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**分别查询/设置普通、插入、可视映射；`:nmap <F8>` 查看当前绑定

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:nmap` / `:imap` / `:xmap`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `<F8>`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:nmap <F8>
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.85 `:nnoremap` / `:inoremap` / `:xnoremap`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**建立对应模式的非递归映射；示例 `:nnoremap <F6> :noh<CR>`

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:nnoremap` / `:inoremap` / `:xnoremap`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `<F6> :noh<CR>`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:nnoremap <F6> :noh<CR>
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.86 `:nunmap` / `:iunmap` / `:xunmap`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**删除对应模式映射；`:iunmap begin` 删除输入映射

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:nunmap` / `:iunmap` / `:xunmap`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `begin`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:iunmap begin
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.87 `:iabbrev` / `:iunabbrev`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:iabbrev author MyName` 定义插入缩写；`:iunabbrev author` 删除

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:iabbrev` / `:iunabbrev`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `author MyName`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:iabbrev author MyName
:iunabbrev author
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.88 `:autocmd`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:autocmd FileType verilog` 查询事件；新规则应放具名组，见第 8 节

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:autocmd`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `FileType verilog`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:autocmd FileType verilog
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.89 `:augroup`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:augroup PersonalSettings` 创建/进入组；配置结束用 `:augroup END`

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:augroup`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `PersonalSettings`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:augroup PersonalSettings
:augroup END
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.90 `:verbose`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:verbose set tags?`、`:verbose nmap <F8>` 显示最后设置来源

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:verbose`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `set tags?`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:verbose set tags?
:verbose nmap <F8>
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.91 `:messages`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**查看当前进程消息及错误记录

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:messages`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:messages
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.92 `:scriptnames`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**列出实际加载脚本

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:scriptnames`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:scriptnames
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.93 `:version`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**查看版本和编译能力

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:version`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:version
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.94 `:checktime`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**检查磁盘文件是否被其他程序改动，与 autoread 配合

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:checktime`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。

使用示例：

```vim
:checktime
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.95 `:mksession`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:mksession layout.vim` 保存布局/文件等会话；恢复 `:source layout.vim`，不等于代码备份

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:mksession`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `layout.vim`：示例文件或目录路径，须换成实际目标；按命令用途决定读取、写入或切换目录。

使用示例：

```vim
:mksession layout.vim
:source layout.vim
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.96 `:help`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:help :命令` 查询 Ex 命令；普通键如 `:help gg`，选项如 `:help 'tags'`

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:help`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `:命令`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:help :命令
:help gg
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.97 `:helpgrep`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:helpgrep ctags` 搜帮助并生成 quickfix，随后 copen/cn 浏览

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:helpgrep`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `ctags`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:helpgrep ctags
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

### 15.98 `:helptags`

它属于 **Vim 内置命令** 的功能。

**作用和参数：**`:helptags 目录/doc` 为本地帮助创建 tags；需要目录写权限

各部分含义：

- `:`：进入 Vim 命令行。
- 命令全名与缩写：`:helptags`；可使用表中列出的形式。
- 后续路径、范围、选项或表达式按“作用和参数”替换；`%` 表示全文件，`10,20` 表示第 10–20 行。
- `目录/doc`：该示例的参数或表达式，具体每部分作用按上方说明理解。

使用示例：

```vim
:helptags 目录/doc
```

先在临时文件或副本中按“作用和参数”准备目标；文本修改可用 u 撤销，但保存、远程执行、系统启动和放弃修改不能一概靠 u 恢复。需要完整语法时执行 `:help :命令全名`。

## 16. 审查结论与阅读范围

本节及后续章节是对前文的源码核查补充，复杂行为以前文引用的实际源码和本节验证结果为准。审查对象是当前软件，而非另一个版本的在线说明。用户请求是完善文档，因此此次没有顺手修改插件算法、键位或配置。

### 16.1 哪些是已确认、哪些仍需验证

| 证据等级 | 可以得出的结论 | 当前覆盖 |
|---|---|---|
| 运行输出确认 | 所检查输入可执行且有预期结果 | 原迁移 29 项；本次 15 项专项检查 |
| 源码确认 | 存在相应入口，能解释参数/代码分支 | 全部用户命令归属、窗口映射、默认初始化、Verilog 限制 |
| 交互待验证 | 批处理不能证明真实使用体验 | GUI 字体/图标、补全菜单、剪贴板、鼠标操作 |
| 外部依赖待验证 | 入口存在，但工具/服务决定能否完成 | 构建调试、联网插件管理、远程文件、归档安装 |

两组检查统计口径不同，不能相加后称作“44 个功能全部成功”。尤其 always 模板的函数执行成功仍会输出不完整代码，详见第 18 节。全部命令列表、内部映射和帮助条目也不是独立功能总数。

### 16.2 源码定位与自查

| 功能 | 源文件（相对 `$VIMRUNTIME`） | 定位方法 |
|---|---|---|
| 个人设置、模板、编译、组合对齐 | user/vimrc | 搜索 SetTitle、CompileRunGcc、Rungdb、TabularizeInput |
| 旧 Verilog 自动化/菜单 | user/bundle/automatic-for-Verilog/ftplugin/verilog.vim | 搜索 AutoArg、AutoInst、GetInstFileName、AlBpn |
| 实例复制生成 | user/plugin/vlog_inst_gen.vim | 搜索 Vlog_Inst_Gen、g:vlog_inst_gen_mode |
| 补全锁/触发规则 | user/autoload/acp.vim、user/plugin/acp.vim | 搜索 lockCount、defineOption、feedPopup |
| 文件树 | user/bundle/nerdtree-master/plugin/NERD_tree.vim、lib/nerdtree/creator.vim | 搜索 initVariable、_bindMappings |
| TagList | user/bundle/taglist.vim/plugin/taglist.vim | 搜索 command!、Tlist_Window_Jump_To_Tag |
| BufExplorer | user/bundle/bufexplorer.zip/plugin/bufexplorer.vim | 搜索 nnoremap、RemoveBuffer |
| WinManager | user/bundle/winmanager/plugin/*.vim | 搜索 GotoNextExplorerInGroup、ShowVariableValue |
| Tabular | user/bundle/tabular/plugin/tabular.vim、autoload/tabular.vim | 搜索 AddTabularPattern、PipeRange |
| EasyAlign | user/plugin/easy_align.vim、user/autoload/easy_align.vim | 搜索 command!、easy_align#align |
| 内置组件 | plugin、autoload、pack/dist/opt | 用 :verbose command 名称、:scriptnames 找实际加载来源 |

例如 `:e $VIMRUNTIME/user/autoload/acp.vim` 只打开源码查看；不要无意保存修改。定位参数说明优先本机帮助；不同版本的插件文档可能与本地实现不同。关键文件 SHA-256 见 [源码指纹](review/reviewed-source-hashes.csv)（本节来源文件在 review 下，合并到主手册后相关证据链接见第 22 节）。

### 16.3 已明确的缺陷和覆盖关系

- Verilog 自动实例查找硬编码 `readfile('tags')`，只读当前目录；`set tags=./tags;,tags` 仅影响 Vim 原生跳转。
- 文件名截取硬编码 `.v`，`.sv` 路径不能推定可用；ANSI/SystemVerilog 复杂声明也不能推定全面支持。
- AlBpn 缺少最后 end；AlBp/AlBn/AlBnn 有空条件。生成之后必须人工修正。
- AcpLock 是计数锁，不是一个开关；AcpUnlock 没有锁时抛错。
- Prev WinManager 的可选参数判断与调用不匹配，文档说明原意，不把反向切换当作已验证。
- NERDTree 默认接管直接目录编辑；F3 或 :e 目录不一定出现 netrw。
- `Tlist_Show_men` 是拼写错误的个人变量；本机真正的变量是 `Tlist_Show_Menu`，当前为 0。`miniBufExpl*` 没有对应插件，不产生该组件功能。
- 主配置把多个行为重复定义，source 时有重定义/累积风险；SetTitle 本身还会追加一条 BufNewFile * 事件。
- 普通/可视/插入映射不等价；插件窗口的 `<buffer>` 映射又能覆盖全局键位。
- 可视 Ctrl+S 的原映射是 `<C-C>w!<CR>`，缺少进入 Ex 的冒号，不能把它视为可靠保存操作；先 Esc 再 :w，或按第 20 节明确重新定义各模式映射。

## 17. 插件窗口内的完整操作

下面的按键只在对应窗口的普通模式使用，不是整套 Vim 的通用键。Ctrl+W 后 h/j/k/l 切换窗口，Ctrl+W 后 w 循环切换。先用 `:echo &filetype` 和 `:echo bufname('%')` 确认当前窗口。当前专用映射以 `:nmap <buffer>` 为准；完整实际快照附在第 22 节。

### 17.1 NERDTree 文件树

| 键 | 作用 | 条件/结果 |
|---|---|---|
| Enter、o | 激活节点 | 目录展开/收起，文件打开 |
| O | 递归展开 | 目录较大时可能耗时 |
| x、X | 关闭目录/关闭子目录 | 在目录节点操作 |
| i、s | 水平/垂直分屏打开 | 文件节点，打开源码窗口 |
| t、T | 标签页打开/静默打开 | T 保持当前标签页焦点 |
| go、gi、gs | 预览打开/水平/垂直 | 打开后尽量保持树的焦点 |
| p、P | 父节点/根节点 | 光标导航，不是粘贴 |
| K、J | 第一个/最后一个子节点 | 树的同层导航 |
| Ctrl+J、Ctrl+K | 下一个/上一个同级节点 | 覆盖该窗口的其他同键映射 |
| C | 当前目录设为树根 | 改变浏览范围 |
| u、U | 上一级目录 | U 保留原根的展开状态 |
| cd | 当前选中目录设为工作目录 | 会影响 ct 的扫描位置 |
| CD | 以当前工作目录作为树根 | 不是 cd 的别名 |
| r、R | 刷新当前节点/刷新根 | 看见其他程序新建文件 |
| I | 切换隐藏文件 | Windows 文件可见性也受筛选设置影响 |
| F、f | 切换文件显示/过滤规则 | f 不是 find |
| B | 显示/隐藏书签区 | 先有书签才有条目 |
| A | 放大/恢复树窗口 | 改窗口宽度 |
| m | 文件操作菜单 | 创建、重命名、复制/移动、删除；菜单具体项以当前插件为准 |
| D | 删除书签 | 书签场景，不等同 m 菜单删除文件 |
| e | 打开节点浏览器 | 对应插件 OpenExpl 行为 |
| ?、q | 帮助/关闭树 | q 不等于退出所有 Vim |

**书签完整示例（NERDTree 组件）：**选工程根目录 → `:Bookmark rtl_demo` → 移动到别处 → `:RevealBookmark rtl_demo` 定位；`:OpenBookmark rtl_demo` 打开，`:BookmarkToRoot rtl_demo` 改根。`:ClearBookmarks rtl_demo` 删除指定书签，`:ClearAllBookmarks` 删除全部；`:ReadBookmarks` 读取、`:WriteBookmarks` 保存、`:EditBookmarks` 编辑文件。默认书签文件来自 `$HOME/.NERDTreeBookmarks`，不能假设 HOME 就是 Windows 用户文件夹；用 `:echo $HOME`、`:echo g:NERDTreeBookmarksFile` 确认。

### 17.2 TagList 符号列表

| 键 | 功能 |
|---|---|
| Enter、双击 | 在已打开源码窗口跳到符号 |
| o | 新分屏打开符号 |
| p、P | 预览符号/在先前窗口打开 |
| t、Ctrl+T | 使用已有标签页/新标签页打开 |
| s | 切换名称与源码顺序排序 |
| +、- | 展开/折叠当前分类 |
| *、= | 全部展开/全部折叠 |
| Space | 显示符号信息 |
| u | 更新当前列表文件 |
| d | 从符号列表移除文件，不删除磁盘源文件 |
| x | 符号窗口放大/恢复 |
| [[、Backspace | 上一个列表文件 |
| ]]、Tab | 下一个列表文件 |
| F1 | 显示/隐藏列表帮助 |
| q | 关闭当前符号窗口 |

**命令参数补全：**`:TlistAddFilesRecursive rtl *.v` 是目录加文件模式，区别于没有筛选的递归加入。`:TlistShowTag 文件 行号`、`:TlistShowPrototype 文件 行号` 必须让文件先被 TagList 处理，或者在启动前设 `g:Tlist_Process_File_Always=1`。调试可以 `:TlistDebug taglist.log` → 重现问题 → `:TlistMessages` → `:TlistUndebug`；日志路径与工作目录相关。

### 17.3 BufExplorer 缓冲区列表

| 键 | 功能/区别 |
|---|---|
| Enter、双击、Tab（按配置） | 选择缓冲区 |
| Shift+Enter、t | 在标签页打开 |
| b | 按插件提示选择打开方式 |
| d、D | 删除缓冲区/彻底清除缓冲区；不是磁盘删除 |
| B | 切换仅当前标签页的缓冲区 |
| T | 切换显示标签页信息 |
| u | 切换未列出的缓冲区 |
| s、S | 选择排序/反向选择排序 |
| r | 反转排序顺序 |
| p、R | 路径拆分显示/相对路径显示 |
| f | 切换查找活动缓冲区 |
| m | 最近使用列表 |
| o | 打开选中缓冲区 |
| F1、q | 列表帮助/关闭 |

先保存有修改标记的文件，再删除缓冲区。该插件内部可能执行卸载/清除操作，不能把 d 当作普通文本 dd。

### 17.4 WinManager 文件浏览器

在组合侧栏的 FileExplorer 窗口：Enter 打开文件，Tab 尝试在另一窗口打开，- 上一级，C 刷新当前工作目录，F5 刷新当前浏览目录，f 收藏目录，p 预览，a 显示全部，R 重命名，D 删除磁盘文件，i 长列表，s 排序种类，r 反向排序，? 帮助，c 把浏览目录设为工作目录。同窗口 F5 是刷新而非编译。

**布局名称语法：**历史配置有 `FileExplorer|TagList` 和后来覆盖它的 `FileExplorer,BufExplorer`，最终值是后者。不要仅凭第一个声明判断实际布局。组内前/后切换命令接收字符串 `'FileExplorer'`，不是数字；复杂布局的插件接口未端到端验证。

## 18. Verilog 自动化：可复现输入、输出和限制

### 18.1 AutoArg：从非 ANSI 声明填充端口列表

**组件：**automatic-for-Verilog。`:call AutoArg()` 或 Shift+F1，无函数参数。`/*autoarg*/` 是插件识别标记，必须在模块头中，独立 input/output/inout 行提供端口来源。

输入：

```verilog
module review_demo(/*autoarg*/);
input clk;
input rst_n;
output done;
assign done = clk;
endmodule
```

执行：

```vim
:set filetype=verilog
:call AutoArg()
```

本机实际生成的头部：

```verilog
module review_demo(/*autoarg*/
    //Inputs
    clk, rst_n,

    //Outputs
    done
);
```

原独立声明仍在后面。函数会先清除原自动端口区再生成，保存前检查是否与手写端口混用。复杂宏、接口及 ANSI 端口不要假定被完整解析。实际完整输出见第 22 节。

### 18.2 AutoInst：依赖当前目录 tags 与 child.v

**组件：**automatic-for-Verilog；区别于 VlogInstGen。`:call AutoInst(0)` 处理当前位置起的实例，`:call AutoInst(1)` 用插件的全部处理模式。数字 0/1 是函数参数，不是行号。源码先查标记实例再读模块定义。

准备同一工程目录里的 child.v：

```verilog
module child(clk, done);
input clk;
output done;
assign done=clk;
endmodule
```

parent.v：

```verilog
module parent(input clk, output done);
child u_child (/*autoinst*/);
endmodule
```

操作：

```vim
:wall
:set noautochdir
:cd D:/你的工程目录
:!ctags -R
:e parent.v
:set filetype=verilog
:2
:call AutoInst(0)
```

本机验证输出：

```verilog
child u_child (/*autoinst*/
    .clk                        (clk                            ),
    .done                       (done                           )
);
```

**关键限制：**只读 cwd 中的 tags，不读 tags 选项，不自动向父目录找；文件路径通过 `.v` 截取，所以 `.sv` 不保证可用。多个同名模块只取首个匹配候选，不能把它当作完整编译器的模块解析。修改模块后先保存并重建 tags。若出现 “tags not exist or need update”，检查 `:pwd`、`:echo filereadable('tags')`、模块名与 tags 文件内容。

### 18.3 AutoDef 和清除函数

**组件：**automatic-for-Verilog。`/*autodef*/` 指定自动信号定义区，`:call AutoDef()` / Shift+F2 扫描已有定义、参数、实例及表达式，生成它推断需要的定义。它是旧文本算法，不能可靠推定所有信号宽度/类型或识别现代 SV 语法，完整工程输出本次未验证。手写信号区可按源码约定用 `/*autodef off*/` 和 `/*autodef on*/` 边界控制；模板标记要保持插件格式。

清除入口：`:call KillAutoArg()`、`:call KillAutoDef()`、`:call KillAutoInst(0)`、`:call KillAutoInst(1)`、`:call KillAuto()`。它们修改当前缓冲区的生成内容，不是卸载插件。操作前保存副本，检查 diff 后再保存；通常 u 可撤销当前进程修改。

### 18.4 实例复制 VlogInstGen

**组件：**独立 vlog_inst_gen 插件。它从当前模块生成新实例文本，主要放到寄存器/剪贴板；不要求当前文件已经有 `/*autoinst*/`。推荐流程：打开被实例化的模块 → ,ig → 打开调用者 → p → 手动修改实例名与端口连接。

模式 0 显示+复制，1 仅复制，2 分屏显示+复制，3 更新特定实例注释区+复制；`,im` 轮换。`g:is_copy_inst_to_doublequotation=1` 才同时复制到默认寄存器；因此若自行设 0，不能再保证 p 得到实例。`g:check_port_declaration` 在源码标注不要设 1；其功能已禁用，不作为可定制开关推荐。

### 18.5 always 模板审查

| 函数 | 输入/操作 | 实际结果与必须修正的内容 |
|---|---|---|
| AlB() | 光标置于插入位置，`:call AlB()` | 插入 `always @(*) begin`…`end`；填组合逻辑并避免锁存器 |
| AlBpn() | `:call AlBpn()` | 正边沿 clk/负边沿 rst_n 模板，但本机输出缺少 always 的最终 end，需补齐 |
| AlBnn() | `:call AlBnn()` | 负边沿 clk/负边沿复位，含 `else if()` 空条件，须填写或删除分支 |
| AlBp() | `:call AlBp()` | 正边沿模板含 `if()`，必须补条件与逻辑 |
| AlBn() | `:call AlBn()` | 负边沿模板含 `if()`，必须补条件与逻辑 |

修正 AlBpn 后应是这样的结构（示例逻辑按真实设计替换）：

```verilog
always @(posedge clk or negedge rst_n) begin
    if (!rst_n) begin
        done <= 1'b0;
    end else begin
        done <= next_done;
    end
end
```

此修正示例没有写回插件或用户工程。执行函数的测试只检查插入结果，未调用仿真器或综合器。

### 18.6 Draw 文本波形

**组件：**automatic-for-Verilog。AddClk() 插入标尺/时钟示意，AddSig() 插入默认 sig 三行示意，AddBus() 插入总线示意，AddBlk() 插入空白绘图区；它们不请求信号名称，不生成仿真波形文件。插入后手工修改显示名称。

在该插件定义的波形区域内使用 Invert()/F8 操作字符波形，AddNeg() 在合适信号行标记 neg。光标不在预期区域时可能无效；不能在任意 RTL 行上把它当逻辑取反快捷键。生成的文本与实际仿真数据没有自动关联。绘图区尺寸来自脚本局部变量 sig_offset/clk_period/clk_num，不是全局用户选项。

### 18.7 RTL 树、导航、注释和 Header

RtlTree、ShowInst()/Ctrl+J、GotoInst()/Ctrl+K、ShowCall() 使用旧插件的实例搜索和树数据，依赖工程可找到对应模块；批量实例、参数宏与条件编译可能影响识别。当前仅确认入口和实现，复杂 RTL 树未验证。

AutoComment()/cl 给当前行加 // 和原作者信息，再执行取消；源码只检查行首 //，含缩进注释的行为不能与 NERDCommenter 等同。AutoComment2()/cm 用先前选择的 '<、'> 标记包裹块注释，使用前先做有效选区；不要误用其全局 cl/cm 映射。

AddHeader()、个人配置的 header 缩写、SetTitle() 是三套不同模板，分别含不同作者/公司/日期规则。审查中 AddHeader 输出了旧作者邮箱和 Quartus II 13.0 文本；这些只是模板元数据，不表示本机已安装该工具。

## 19. 当前配置的实际效果与完整选项查找

### 19.1 常用配置的最终含义

| 项目 | 当前来源/行为 | 如何检查/修改 |
|---|---|---|
| 缩进 | 4 列，expandtab；文件类型插件可局部改写 | `:verbose setlocal ts? sts? sw? et?` |
| 折叠 | indent，foldlevel=30，默认展开较多 | `:setlocal foldlevel=0` 折叠，zR 展开 |
| 换行 | nowrap | `:setlocal wrap` 仅改变显示，不改变文件实际行 |
| 搜索 | 最终 noignorecase，hlsearch/incsearch | `:set ignorecase smartcase` 作为可选定制 |
| 替换 | gdefault | :s 默认行内全替换；nogdefault 恢复常见默认语义 |
| 工作目录 | autochdir | 工程任务建议临时 noautochdir + cd |
| 编码 | encoding UTF-8；fileencodings 最后包含多种旧编码 | `:verbose set enc? fenc? fencs?` 区分内存、当前文件、探测列表 |
| 自动保存/重读 | autowrite/ autoread | autowrite 只在支持的切换/命令时写入，不是定时 autosave |
| 恢复 | noundofile、nobackup、noswapfile | undo 仍在当前会话存在；退出后不承诺持久恢复 |
| 状态行 | 路径、格式、类型、位置、日期；laststatus=2 | `:verbose set statusline? laststatus?` |
| GUI | Courier_new 14、bold，25×108，winpos 500 150，菜单/工具栏/右滚动条 | 终端未必体现这些 GUI 选项；用 gVim 交互核实 |
| 行高亮 | InsertEnter 开启，InsertLeave 关闭 | cursorline 不会一直保持开启；看当前模式 |
| 鼠标和选择 | mouse=a，selection=exclusive，selectmode=mouse,key | 末端字符可能不含选区，鼠标可能进入 Select 模式 |
| 历史 | history=1000，viminfo+=! | 持久历史不等于文件备份；不要把敏感口令放命令行 |
| 工具 shell | cmd.exe、noshellslash、特定引用/重定向 | 不要混入 PowerShell 的单引号和调用规则 |

局部值随 buffer 改变，测试窗口快照不是永久配置。`set` 只显示非默认/相关值，完整选项可 `:set all`，官方选项表 `:help option-list`；逐条参数 `:help '选项全名'`。本机完整选项快照附第 22 节。

### 19.2 插件选项必须区分默认值、输入值和状态变量

| 设置 | 本机初始化/配置 | 定制建议与时机 |
|---|---|---|
| g:NERDTreeWinSize | 默认 31 | 启动前设 35 等值 |
| g:NERDTreeHijackNetrw | 默认 1 | 若想 netrw 浏览目录，启动前设 0，并重启检查 |
| g:NERDTreeBookmarksFile | HOME 派生路径 | 可设到明确的可写用户目录，先复制旧书签 |
| g:NERDTreeChDirMode | 默认 0，但全局 autochdir 另起作用 | 不能只改此变量就断言目录固定 |
| g:Tlist_WinWidth | 个人设 30 | 启动前改；窗口已开需重开 |
| g:Tlist_Show_Menu | 默认 0 | 个人的 Show_men 拼写不生效；正确设 Show_Menu=1 |
| g:Tlist_Process_File_Always | 默认 0 | 想闭侧栏查询符号时启动前设 1 |
| g:indent_guides_guide_size | 个人设 1 | 辅助线宽度 |
| g:indent_guides_enable_on_vim_startup | 插件默认 1 | 想默认不开，启动前设 0；enable/disable 是即时操作 |
| g:indent_guides_exclude_filetypes | 默认 ['help'] | 可增加 nerdtree、bufexplorer 等类型 |
| g:acp_enableAtStartup | 默认 1 | 启动前设 0 停止自动启动 |
| g:acp_behaviorKeywordLength | 默认 2 | 至少多少前缀字符触发；启动前改，-1 禁用该规则 |
| g:acp_behaviorFileLength | 默认 0 | 路径文件名触发阈值；结合规则上下文 |
| g:acp_completeOption | 默认 '.,w,b,k' | 当前/窗口/其他缓冲区/字典来源；不表示自动索引整个工程 |
| g:acp_behaviorSnipmateLength | 默认 -1 | 本机未安装 SnipMate，不应仅改阈值声称有片段引擎 |
| g:acp_behaviorPythonOmniLength | 默认 0 | 代码还检查 has('python')，不等于 Python3/dyn 一定支持 |
| g:vlog_inst_gen_mode | 脚本硬赋值 0 | 用户覆盖放 after/plugin；不能提前赋值后假定未被覆盖 |
| g:is_copy_inst_to_doublequotation | 硬赋值 1 | 关闭后默认寄存器 p 不保证得到实例 |

`g:indent_guides_autocmds_enabled`、acp 锁计数、NERDTree 当前树对象、Tlist 内部缓存等是运行状态，不建议手工改。automatic-for-Verilog 的 s:vlog_arg_margin、s:vlog_inst_margin、s:autodef_max_len 是**脚本局部值**，在 vimrc 写同名 g: 不生效；要修改插件副本并记录补丁。

全部源码中可见的入口已在插件源码功能索引中列出，但并非每个 let 都是公共选项。先找到读取点和初始化顺序，再判断是否适合定制。

### 19.3 对齐参数逐项解释

Tabular 的字段与分隔符都会参与列布局。格式中的 l/r/c 表示左/右/居中，后面的数字是下一字段之前的填充空格数，不是列号或匹配次数。多段格式依次使用并循环。例如 `:Tabularize /,/r1c1l0` 依次将字段右对齐并填 1 空格、居中并填 1 空格、左对齐并填 0 空格，再循环。命名 first_comma 的 `/^[^,]*\zs,/` 含义：^ 行首、[^,]* 连续非逗号、\zs 把真正匹配的起点放到此处、, 只匹配第一个逗号。

当前 `,r` 的 `/reg/l0r1`、`,w` 的 `/wire/l0r1` 是普通字符串匹配，不带单词边界；也可能匹配长标识符中的 reg/wire 子串。如需严格匹配关键字，可在临时文件比较 `:Tabularize /\<wire\>/l0r1` 的结果后另设快捷键。`*`、`[` 等在 Vim 正则中的意义与常见 PCRE 不完全一样，不要未经验证照搬其他工具的转义规则。EasyAlign 是另一解析规则，不能复制这些格式当作等价参数。

## 20. 可维护的定制与重载流程

### 20.1 修改前先确定作用域

1. 改显示/缩进：用户 set/setlocal；文件类型差异放 after/ftplugin。
2. 改按键：用户 after/plugin；插件 ftplugin 晚加载时考虑 after/ftplugin。
3. 改插件选项：初始化前设置支持的 g: 变量；硬赋默认值的变量需加载后覆盖。
4. 改生成算法/局部常量：编辑迁移的用户插件副本，保存差异，不改 Vim 官方运行库。
5. 改工具路径/扫描规则：Ctags 路径及参数；编译工具各自配置。

主配置历史上不是幂等脚本，不要反复 `:source $MYVIMRC`。个人新脚本用 command!、function! 和具名 augroup，测试完成后重启整个 Vim 确认加载顺序。

### 20.2 不改变软件的定制示例

下面仅是模板，未自动安装。新建 `user/after/plugin/personal.vim`，保存后重启：

```vim
" 可重复定义的个人命令。
command! ProjectTags execute '!' . shellescape(g:Tlist_Ctags_Cmd) . ' -R --exclude=.git --exclude=build --exclude=sim'
nnoremap <silent> <leader>tg :ProjectTags<CR>
" 运行前手动固定工程根目录，避免 autochdir 扫描范围改变。
" 常规搜索与替换语义。
set ignorecase smartcase nogdefault
" 显式比较/保存操作，减少历史映射的尾随空格。
nnoremap <C-S> :w<CR>
nnoremap <C-F3> :BufExplorer<CR>
xmap <BS> <Plug>NERDCommenterToggle
```

ProjectTags 创建标签但不更改工作目录；不要把它解释成自动识别工程根。新增对照菜单等示例需要真实输入后验证。

### 20.3 文件类型定制与全局冲突

新建 `user/after/ftplugin/verilog.vim` 可写：

```vim
setlocal tabstop=4 softtabstop=4 shiftwidth=4 expandtab
nnoremap <buffer> <F10> :call Invert()<CR>
nnoremap <buffer> <leader>va :call AutoArg()<CR>
nnoremap <buffer> <leader>vd :call AutoDef()<CR>
nnoremap <buffer> <leader>vn :call AutoInst(0)<CR>
```

这只增加局部入口，**不会清除旧插件已经建立的全局 F8/cl/cm**。要消除污染，需把旧用户插件的 `map` 改成明确模式的 `<buffer>` 映射，重启后检查普通文件与 Verilog 两种场景。插件还用全局 vlog_plugin 阻止重复初始化，不能简单把原全局 map 全部替换为 buffer 后期待每个新 Verilog 缓冲区自动有键；应把“全局函数初始化”和“每缓冲区映射安装”分开。文档示例不是已经完成的软件修复。

### 20.4 编译功能如何正确改造

当前 CompileRunGcc/Rungdb 是原样历史函数。完整 Windows 构建应考虑：保存 → 确定工程根和输出目录 → 用 shellescape 引用所有文件路径 → 检查 v:shell_error → 成功后运行 .exe → 错误进入 quickfix → 不跨语言误用 g++。Java 类名/包路径与文件绝对路径不同，shell 脚本也需要解释器；不能只换 vim81 到 vim92 路径就解决。

推荐先用项目真实构建命令验证，再设置 `makeprg`/`errorformat`；不是由 Vim 内置编译 C/Java。外部开发环境尚未安装/确认，本次只写说明，不声称这项已修复。

### 20.5 定制后的验证

按顺序：干净启动 → messages → verbose set/map/command → 临时输入操作 → 保存前看 diff → 普通文件与目标文件类型都试 → 重启再试。若 GUI 相关，用实际 gVim。记录修改文件、目的、原值、验证方法，更新插件时重新检查。

## 21. 从任务出发的完整操作路线

### 21.1 浏览现有 RTL 工程并跳定义

先 `:set noautochdir`，cd 根目录，pwd 确认，NERDTree 打开文件；wall 保存、ct 生成 tags；tags 选项配置父目录查找；在源码名字上 Ctrl+]，同名用 tselect，Ctrl+T 返回。TagList 用 tl 检查当前模块符号；修改后 TlistUpdate，跨文件索引仍要重新 ct。树根、cwd 和缓冲区文件目录是三个概念，各自检查。

### 21.2 新增模块及实例

先写正确模块声明；header/文件头只提供文本，替换公司作者/固定日期；选择采用 VlogInstGen 的复制模式或 AutoInst 的自动区，不混淆前置条件。补连接、参数及宽度；对齐用 Tabular/EasyAlign；注释用 NERDCommenter；用真实仿真/综合工具验证，然后保存。Vim 插件不能代替 RTL 逻辑验证。

### 21.3 批量修改文本

先保存副本，用 vimgrep 查看范围，再局部 substitute c 确认。gdefault 已开启，必要时先 nogdefault。用明确行范围/选区避免 Tabular 自动扩展相邻行。通过 quickfix 在文件间定位，谨慎用 argdo/bufdo 保存。操作后查看 diff，而不是只凭命令无错判断正确。

### 21.4 故障排查决策表

| 症状 | 优先检查 | 对应组件 |
|---|---|---|
| 命令不存在 | command 名称、scriptnames、大小写、filetype | 相应插件是否加载 |
| 按键行为不对 | verbose nmap/imap/xmap、nmap buffer | 模式、全局/局部覆盖 |
| 标签原生跳转失败 | cwd、tags 选项、文件保存及生成范围 | Vim 标签接口+Ctags |
| AutoInst 失败而 Ctrl+] 正常 | cwd/tags 是否直接存在、文件扩展名、标记 | 旧 Verilog 硬编码查找 |
| 文件树看不见新文件 | r/R、I、过滤设置 | NERDTree |
| 普通目录变成树 | NERDTreeHijackNetrw 默认值 | NERDTree 与 netrw 接管 |
| 补全没有候选 | 已有词、阈值、锁计数、AcpEnable、可用语言函数 | AutoComplPop/Vim 补全 |
| 生成模板无法编译 | 占位条件、end 配对、RTL工具错误 | 旧模板与实际工程逻辑 |
| 中文乱码 | enc/fenc/fencs、原文件编码 | Vim 多字节读写 |
| 保存后退出无法恢复 | undo/swap/backup 是否开启、备份文件 | 配置的恢复策略 |
| 外部程序报错 | executable/exepath、shell 引用、权限/退出码 | 外部工具，不是 Vim 文件类型 |

## 22. 审查证据、完整性与维护

### 22.1 本次新增验证材料

- [审查报告](review/审查报告.md)：发现的问题、判断依据和验证边界。
- [15 项检查结果](review/review-results.txt)：函数执行及专项输出验证。
- [AutoArg 实际输出](review/AutoArg-output.v)、[AutoInst 实际输出](review/AutoInst-output.v)。
- [AlBpn 实际输出](review/AlBpn-output.v)：缺少 end 的证据；其余模板和 Draw 输出同目录。
- [文件树窗口清单](review/NERDTree-window.txt)、[TagList 窗口清单](review/TagList-window.txt)、[BufExplorer 窗口清单](review/BufExplorer-window.txt)。
- [插件变量快照](review/plugin-current-variables.txt)、[全部 Vim 选项快照](review/all-current-options.txt)。
- [源码指纹](review/reviewed-source-hashes.csv)、[审查前手册备份](review/手册审查前备份.md)。

所有实验只用工作目录内示例。review-document.vim 会创建/覆盖 review 输出与 rtl-demo 示例，并读取真实软件；不会修改实际软件。快照进程在测试中启停过插件，瞬时状态不等于默认值。

### 22.2 完整性边界

已提供全部启动用户命令入口、常用内置操作、全部官方模式索引、插件窗口映射、菜单/函数入口、主要有效设置、定制时机和实际案例。Vim 有上千索引条目、大量选项/内置函数，且插件按窗口动态注册；“完整手册”不能合理承诺任意外部工具/RTL语法/联网环境都已验证。全部原生参数的权威来源为本机帮助：`:help index`、`:help option-list`、`:help functions`、`:help vim-variable`，其中内置函数并非每个都对应可直接输入的 Ex 命令。

本文保留速查和卡片供不同阅读方式使用；批量生成部分的通用提示不取代本次审查的具体结论。更新附件可运行 inventory.vim 和 build-help-navigation.ps1；build-command-cards.ps1 已修改为保留第 16 节之后的审查补充，重生成后仍需校核内容。add-component-columns.ps1 是一次性迁移脚本，不应对已有组件列的版本重复运行。

### 22.3 修改范围

本次仅更新文档和验证脚本，没有改变用户键位、插件算法、GUI 设置，没有安装/卸载新组件，没有向旧 vim81 写入。发现的软件缺陷在文档中明确说明；若后续要求修复，应单独按具体行为修改与验证，不能把手册的修正示例说成软件已修好。
