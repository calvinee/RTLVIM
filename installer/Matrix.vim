set nomore noconfirm
let s:results=[]
function! Check(name, ok) abort
  call add(s:results,(a:ok?'PASS ':'FAIL ').a:name)
endfunction
function! Run(name, command) abort
  try
    execute a:command
  catch
    call add(s:results,'FAIL '.a:name.': '.v:exception)
  endtry
endfunction
function! Buffer(lines) abort
  enew!
  call setline(1,a:lines)
  execute 'setfiletype '.($RTLEXT ==# 'sv' ? 'systemverilog' : 'verilog')
  normal! gg
endfunction
function! Features() abort
  call Check('opened requested HDL file', expand('%:e') ==# $RTLEXT)
  call Check('syntax highlights module keyword', synIDattr(synID(1,1,1),'name') =~? 'statement')
  call Check('filetype indentation script ran', exists('b:did_indent'))
  call Check('local runtime', $VIMRUNTIME !~? 'vim81' && $VIMRUNTIME =~ 'Matrix QA')
  call Buffer(['module sample(input clk, output done);','assign done = clk;','endmodule'])
  execute "normal \<BS>"
  call Check('Backspace toggles NERDCommenter', getline(1) =~ '^\s*//')
  execute "normal \<BS>"
  normal ,ig
  call Check(',ig generates instance', getreg('"') =~ 'sample' && getreg('"') =~ '\.clk')
  execute "normal \<C-n>"
  call Check('Ctrl+N opens NERDTree', exists('b:NERDTree'))
  NERDTreeToggle
  call Buffer(['a=1','long_a=2'])
  normal ,=
  call Check(',= aligns with Tabular', match(getline(1),'=') == match(getline(2),'='))
  call Buffer(['x=1','long_x=2'])
  1,2EasyAlign =
  call Check('EasyAlign aligns equals', match(getline(1),'=') == match(getline(2),'='))
  normal .ig
  call Check('.ig toggles Indent Guides', get(g:,'indent_guides_autocmds_enabled',0))
  IndentGuidesDisable
  normal wm
  call Check('wm opens WinManager', winnr('$')>1)
  WMClose
  enew!
  execute 'edit '.fnameescape($RTLROOT.'/sample.'.$RTLEXT)
  set noautochdir
  execute 'cd '.fnameescape($RTLROOT)
  silent normal ct
  call Check('ct writes recursive HDL tags', filereadable('tags') && join(readfile('tags'),"\n") =~ 'sample')
  normal tl
  call Check('tl renders symbol in TagList', bufwinnr('__Tag_List__')>0 && join(getbufline('__Tag_List__',1,'$'),"\n") =~ 'sample')
  TlistClose
  BufExplorer
  call Check('BufExplorer renders opened HDL file', join(getline(1,'$'),"\n") =~ 'sample\.'. $RTLEXT)
  call Buffer(['module demo(/*autoarg*/);','input clk;','output done;','endmodule'])
  execute "normal \<S-F1>"
  call Check('Shift+F1 generates AutoArg ports', join(getline(1,5),"\n") =~ 'clk,')
  RainbowToggle
  call Check('Rainbow creates syntax group', exists('b:active') && hlexists('lv1c'))
  AcpDisable
  AcpEnable
  call Check('AutoComplPop registers insert trigger', exists('#AcpGlobalAutoCommand#CursorMovedI'))
  silent PluginList
  call Check('Vundle lists migrated bundles', join(getline(1,'$'),"\n") =~? 'nerdtree')
endfunction
call Run('feature suite','call Features()')
call writefile(s:results,$RTLOUT)
qa!
