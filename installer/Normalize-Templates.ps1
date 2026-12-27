param([Parameter(Mandatory)][string]$Runtime)
$utf8 = [Text.UTF8Encoding]::new($false)
$path = Join-Path $Runtime 'user/vimrc'
$config = [IO.File]::ReadAllText($path)
$config = $config.Replace('NOVAstar  Copyright  (c) NOVAstar  Company Confidential','[ORGANIZATION] - Copyright (c) [YEAR] [RIGHTSHOLDER]').Replace('Hardware DPT','[DEPARTMENT]').Replace('AUTHOR         XXX','AUTHOR         [AUTHOR]').Replace('2018-08-14         xxxxxx','[DATE]             [AUTHOR]').Replace('Author: zll','Author: [AUTHOR]').Replace('zhnlion@126.com','author@example.invalid').Replace('zhnllion@126.com','author@example.invalid')
$config = $config.Replace('au BufRead,BufNewFile *  setfiletype txt', 'au BufRead,BufNewFile *  setfiletype FALLBACK txt')
$config += @'

" Keep migrated Verilog automation available in SystemVerilog buffers too.
let g:tlist_systemverilog_settings = 'SystemVerilog;m:module;p:port;I:interface;K:package;C:class;f:function;t:task;r:variable;n:net;c:constant'
augroup RTLvimFiletypes
  autocmd!
  autocmd BufRead,BufNewFile *.v,*.vh if &l:filetype ==# '' || &l:filetype ==# 'txt' | setlocal filetype=verilog | endif
  autocmd BufRead,BufNewFile *.sv,*.svh if &l:filetype !=# 'systemverilog' | setlocal filetype=systemverilog | endif
  autocmd FileType systemverilog execute 'source ' . fnameescape(g:migration_user . '/bundle/automatic-for-Verilog/ftplugin/verilog.vim')
augroup END
syntax enable
filetype plugin indent on
'@
[IO.File]::WriteAllText($path,$config,$utf8)
$path = Join-Path $Runtime 'user/bundle/automatic-for-Verilog/ftplugin/verilog.vim'
$plugin = [IO.File]::ReadAllText($path)
# Change generated text only. Keep file-level notices and attribution lines.
$plugin = $plugin.Replace('Author        : jxiao','Author        : [AUTHOR]').Replace('Email         : moonlightbrother@gmail.com','Email         : author@example.invalid').Replace('WHATSOEVER AND XD503 SPECIFICALLY DISCLAIMS ANY','WHATSOEVER AND [RIGHTSHOLDER] DISCLAIMS ANY').Replace('Copyright @ 2006 XIDIAN 503 ROOM.','Copyright (c) [YEAR] [RIGHTSHOLDER].').Replace(' . "Xxx."',' . "[RIGHTSHOLDER]."')
$plugin = $plugin.Replace('Comment by jxiao" . $USER .','Comment by [AUTHOR]" .').Replace("Comment by jxiao'.`$USER.", "Comment by [AUTHOR]'.")
[IO.File]::WriteAllText($path,$plugin,$utf8)

