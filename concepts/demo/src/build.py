# gộp page.html + style.css + data.js + game.js thành index.html
import os,base64
os.chdir(os.path.dirname(os.path.abspath(__file__)));r=lambda f:open(f,encoding='utf8').read()
font='data:font/ttf;base64,'+base64.b64encode(open('../assets/LilitaOne-Regular.ttf','rb').read()).decode()
t=r('page.html').replace('<link rel="stylesheet" href="style.css">','<style>\n'+r('style.css').replace('FONT',font)+'</style>').replace('<script src="data.js"></script><script src="game.js"></script>','<script>\n'+r('data.js')+r('game.js')+'</script>')
open('../index.html','w',encoding='utf8').write(t)
