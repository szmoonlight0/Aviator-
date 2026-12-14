
<!DOCTYPE html>
<html lang="en">
<head>
<meta charset="UTF-8">
<meta name="viewport" content="width=device-width,initial-scale=1">
<title>Crash AI Analyzer V3</title>
<style>
*{box-sizing:border-box}
body{
 margin:0;background:#080e19;color:#fff;
 font-family:Arial;padding:16px
}
main{max-width:800px;margin:auto}
h1{color:#42e5a0}
.card{
 background:#142238;border:1px solid #293e59;
 padding:16px;border-radius:13px;margin:13px 0
}
.grid{display:grid;grid-template-columns:1fr 1fr;gap:10px}
.stat{background:#20334c;padding:14px;border-radius:9px}
.stat small{color:#aabbd0}
.stat h2{margin:8px 0;color:#43e5a1}
input,button{
 width:100%;padding:13px;margin:6px 0;
 border:0;border-radius:8px;font-size:15px
}
input{background:#091525;color:white;border:1px solid #52647b}
button{background:#42e5a0;color:#071b14;font-weight:bold}
.secondary{background:#354b68;color:white}
.result{
 text-align:center;background:#0b1929;
 border:1px solid #31516d;padding:20px;border-radius:12px
}
.result h2{font-size:30px;color:#42e5a0}
.note{color:#aabbd0;font-size:12px;line-height:1.6}
.history{display:flex;flex-wrap:wrap;gap:7px}
.tag{padding:9px;background:#263d58;border-radius:7px}
canvas{width:100%;height:180px}
</style>
</head>
<body>
<main>
<h1>🚀 CRASH AI ANALYZER</h1>
<p class="note">Historical statistical analysis dashboard</p>

<div class="card">
<h3>Enter Previous Crash Point</h3>
<input id="point" type="number" min="1"
 step="0.01" placeholder="Example: 2.45">
<button onclick="addPoint()">ADD MULTIPLIER</button>
<button class="secondary" onclick="demo()">LOAD DEMO HISTORY</button>
</div>

<div class="card">
<h3>📊 Historical Statistics</h3>
<div class="grid">
<div class="stat"><small>Total rounds</small><h2 id="total">0</h2></div>
<div class="stat"><small>Average</small><h2 id="avg">0x</h2></div>
<div class="stat"><small>Median</small><h2 id="median">0x</h2></div>
<div class="stat"><small>Highest</small><h2 id="highest">0x</h2></div>
<div class="stat"><small>Above 2x</small><h2 id="above">0%</h2></div>
<div class="stat"><small>Above 5x</small><h2 id="above5">0%</h2></div>
</div>
</div>

<div class="card">
<h3>🔮 Next Round</h3>
<div class="result">
<p>Next crash point</p>
<h2 id="prediction">UNKNOWN</h2>
<p id="confidence" class="note">
Insufficient historical data
</p>
</div>
<p class="note">
This is deliberately not a numerical prediction.
Past crash points cannot reliably establish the next result.
</p>
</div>

<div class="card">
<h3>📈 Historical Chart</h3>
<canvas id="chart" width="800" height="180"></canvas>
</div>

<div class="card">
<h3>📋 Recent History</h3>
<div id="history" class="history"></div>
<br>
<button class="secondary" onclick="exportCSV()">EXPORT CSV</button>
<button class="secondary" onclick="clearData()">CLEAR HISTORY</button>
</div>

<p class="note">
For educational analysis only. No guaranteed predictions,
betting recommendations, or future-result access.
</p>
</main>

<script>
let points=JSON.parse(localStorage.getItem("crashV3")||"[]");

function save(){
 localStorage.setItem("crashV3",JSON.stringify(points));
}

function median(a){
 let s=[...a].sort((x,y)=>x-y);
 return s.length%2?s[(s.length-1)/2]:
 (s[s.length/2-1]+s[s.length/2])/2;
}

function addPoint(){
 let el=document.getElementById("point");
 let v=Number(el.value);
 if(!Number.isFinite(v)||v<1||v>100000){
  alert("Enter a valid multiplier.");
  return;
 }
 points.push(Number(v.toFixed(2)));
 points=points.slice(-1000);
 save();el.value="";render();
}

function render(){
 let n=points.length;
 let avg=n?points.reduce((a,b)=>a+b,0)/n:0;
 let count=(threshold)=>n?
  points.filter(v=>v>=threshold).length/n*100:0;

 document.getElementById("total").textContent=n;
 document.getElementById("avg").textContent=avg.toFixed(2)+"x";
 document.getElementById("median").textContent=
  n?median(points).toFixed(2)+"x":"0x";
 document.getElementById("highest").textContent=
  n?Math.max(...points).toFixed(2)+"x":"0x";
 document.getElementById("above").textContent=
  count(2).toFixed(1)+"%";
 document.getElementById("above5").textContent=
  count(5).toFixed(1)+"%";

 document.getElementById("prediction").textContent=
  n>=30?"UNKNOWN":"NEED MORE DATA";
 document.getElementById("confidence").textContent=
  n>=30?
  "Historical sample available. Next outcome remains unknown.":
  "Record at least 30 rounds for a larger historical sample.";

 let hist=document.getElementById("history");
 hist.innerHTML="";
 points.slice(-50).reverse().forEach(v=>{
  let span=document.createElement("span");
  span.className="tag";
  span.textContent=v.toFixed(2)+"x";
  hist.appendChild(span);
 });

 drawChart();
}

function drawChart(){
 let c=document.getElementById("chart");
 let ctx=c.getContext("2d");
 let d=points.slice(-40);
 ctx.clearRect(0,0,c.width,c.height);
 if(!d.length){
  ctx.fillStyle="white";
  ctx.fillText("No data yet",20,30);
  return;
 }
 let max=Math.max(5,...d);
 let bw=c.width/d.length;
 d.forEach((v,i)=>{
  let h=(v/max)*(c.height-15);
  ctx.fillStyle=v<2?"#ff8181":
   v<10?"#ffd36b":"#43e5a1";
  ctx.fillRect(i*bw+2,c.height-h,bw-4,h);
 });
}

function demo(){
 points=[1.10,1.25,2.30,1.01,3.40,1.80,
 5.20,1.25,2.10,1.60,8.40,1.03,1.90,3.10,
 1.35,2.40,1.12,4.50,1.75,2.80];
 save();render();
}

function clearData(){
 if(confirm("Delete all history?")){
  points=[];save();render();
 }
}

function exportCSV(){
 let csv="Multiplier\n"+points.join("\n");
 let a=document.createElement("a");
 let url=URL.createObjectURL(
  new Blob([csv],{type:"text/csv"})
 );
 a.href=url;a.download="crash-history.csv";
 a.click();URL.revokeObjectURL(url);
}

render();
</script>
</body>
</html>
