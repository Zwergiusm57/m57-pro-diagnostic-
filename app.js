const pages = ["dashboard","diagnose","live","assistant","history"];
const titles = {dashboard:"Fahrzeug-Cockpit",diagnose:"Diagnosezentrum",live:"Live-Daten",assistant:"KI-Reparaturassistent",history:"Fahrzeugakte"};
let selectedModule = "";
function showPage(name){
  pages.forEach(p=>document.getElementById("page-"+p).classList.toggle("active",p===name));
  document.querySelectorAll(".nav-btn").forEach(b=>b.classList.toggle("active",b.dataset.page===name));
  document.getElementById("page-title").textContent=titles[name]||"M57 PRO";
  window.scrollTo({top:0,behavior:"smooth"});
}
document.querySelectorAll(".nav-btn").forEach(b=>b.addEventListener("click",()=>showPage(b.dataset.page)));
document.querySelectorAll("[data-goto]").forEach(b=>b.addEventListener("click",()=>{
  if(b.dataset.mode) selectModule(b.dataset.mode==="full"?"Komplettdiagnose":b.dataset.mode);
  showPage(b.dataset.goto);
}));
function selectModule(name){
  selectedModule=name;
  document.getElementById("selected-module").textContent=name;
  document.getElementById("module-description").textContent=`${name} ausgewählt. Nach Implementierung der THOR-Kommunikation kann dieser Bereich gezielt abgefragt werden.`;
  document.getElementById("scan-note").textContent="Vorbereitung abgeschlossen – es wurde noch kein Steuergerät angesprochen.";
}
document.querySelectorAll("[data-module]").forEach(b=>b.addEventListener("click",()=>selectModule(b.dataset.module)));
document.getElementById("scan-btn").addEventListener("click",()=>{
  document.getElementById("scan-note").textContent="Nicht ausgeführt: Die echte Adapter- und BMW-Protokollanbindung ist in dieser Version noch nicht vorhanden.";
});
document.getElementById("connect-btn").addEventListener("click",()=>{
  document.getElementById("connect-note").textContent="Bitte zuerst manuell mit dem WLAN des THOR-Adapters verbinden. Die App hat noch keine bestätigte Protokollverbindung.";
  document.getElementById("adapter-pill").textContent="NICHT IMPLEMENTIERT";
});
function analyzeSymptom(){
  const symptom=document.getElementById("symptom").value.trim();
  const conditions=document.getElementById("conditions").value;
  const work=document.getElementById("work-done").value.trim();
  const out=document.getElementById("analysis-output");
  if(!symptom){out.innerHTML='<div class="empty-state"><b>Bitte Symptom eingeben</b><p>Zum Beispiel: Leistungsverlust unter Last oder Fehlercode 3FF1.</p></div>';return;}
  const s=symptom.toLowerCase();
  let title="Allgemeine Diagnose – weitere Informationen nötig";
  let steps=["Fehlerspeicher aller relevanten Steuergeräte auslesen und Fehlerstatus (aktuell / sporadisch) notieren.","Fehler unter den Bedingungen reproduzieren, unter denen er auftritt.","Relevante Live-Daten als Soll-/Ist-Vergleich aufzeichnen.","Stecker, Leitungen, Massepunkte und sichtbare Undichtigkeiten prüfen, bevor Teile ersetzt werden."];
  let reason="Das Symptom ist noch nicht eindeutig einem Bauteil zuzuordnen. Ein Fehlercode allein beweist normalerweise nicht, dass das genannte Bauteil defekt ist.";
  if(/ladedruck|turbo|leistung|notlauf|zieht nicht|boost/.test(s)){
    title="Motorleistung / Ladedruck prüfen";
    steps=["Fehlercodes der DDE auslesen und Freeze-Frame- bzw. Umgebungsdaten sichern.","Ladedruck Soll/Ist bei einer kontrollierten Messfahrt vergleichen; zusätzlich Luftmasse und Umgebungsdruck beachten.","Unterdruckleitungen, Druckwandler, Unterdruckversorgung und Ansteuerung der Turbolader prüfen.","Ladeluftschläuche, Ladeluftkühler, Verbindungen und Ansaugtrakt auf Undichtigkeiten prüfen.","Erst danach die mechanische Verstellung und den Zustand der Turbolader beurteilen."];
    reason="Bei Leistungsverlust können unter anderem Undichtigkeiten, Unterdruck-/Regelprobleme, Sensorwerte oder eine mechanische Störung beteiligt sein. Nicht direkt den Turbolader ersetzen.";
  }else if(/rail|kraftstoff|einspritz|injektor|startet schlecht|springt schlecht/.test(s)){
    title="Kraftstoffversorgung / Einspritzung prüfen";
    steps=["DDE-Fehlercodes und Startbedingungen dokumentieren.","Raildruck Soll/Ist beim Starten und im Leerlauf vergleichen.","Niederdruckversorgung, Kraftstofffilter und Leitungen prüfen.","Injektor-Korrekturwerte nur unter den vorgeschriebenen Betriebsbedingungen bewerten.","Bei Verdacht einen fachgerechten Rücklaufmengentest durchführen."];
    reason="Ein auffälliger Raildruck oder Startfehler kann mehrere Ursachen haben. Korrekturwerte allein reichen nicht für eine sichere Injektor-Diagnose.";
  }else if(/getriebe|wandler|schalt|ruck|eg s|eg s|6hp/.test(s)){
    title="Automatikgetriebe 6HP28 prüfen";
    steps=["EGS-Fehlerspeicher samt Umgebungsdaten auslesen.","Getriebeöltemperatur und Fehlerbedingungen dokumentieren.","Schaltverhalten, Gang-Soll/Ist und Wandler-Schlupf mit geeigneter Diagnose aufzeichnen.","Ölstand nach der korrekten ZF-Prüfprozedur und auf Undichtigkeiten prüfen.","Bei mechanischen Geräuschen oder starkem Schlupf Belastungsfahrten vermeiden und fachlich prüfen lassen."];
    reason="Schaltprobleme können von Ölstand, Temperatur, Adaptionswerten, Mechatronik oder mechanischem Verschleiß kommen. Keine Getriebeadaption blind zurücksetzen.";
  }else if(/temperatur|kühlwasser|thermostat|heiz/.test(s)){
    title="Kühlkreislauf / Temperaturregelung prüfen";
    steps=["Kühlmitteltemperatur im Kaltstartverlauf mit einem unabhängigen Messwert plausibilisieren.","Thermostatfunktion und Temperaturverlauf unter gleichmäßiger Fahrt beobachten.","Kühlmittelstand, Entlüftung und sichtbare Leckagen kontrollieren.","Sensorstecker und Leitungen auf Kontaktprobleme prüfen."];
    reason="Eine niedrige Anzeige kann von Thermostat, Sensorik oder Betriebsbedingungen kommen. Nicht nur anhand eines einzelnen Momentwerts entscheiden.";
  }else if(/3ff1|luftmasse|luftmassenmesser|lmm/.test(s)){
    title="Luftmassenmessung / Ansaugsystem prüfen";
    steps=["DDE-Fehlercode samt Zusatzinformationen auslesen.","Luftmasse Soll/Ist und AGR-Ansteuerung unter definierten Bedingungen vergleichen.","Luftfilter, Ansaugweg, Stecker und Kabel des Luftmassenmessers prüfen.","Auf Undichtigkeiten und unplausible Druck-/Temperatursensorwerte achten.","Sensor erst nach Messprüfung und Leitungsprüfung als Ursache einstufen."];
    reason="Ein Luftmassen-Fehler kann durch Sensor, Verkabelung, Ansaug-/Ladeluftleck oder AGR-System verursacht werden.";
  }
  out.innerHTML=`<div class="analysis-result"><span class="pill blue-pill">VORLÄUFIGER PRÜFPLAN</span><h3 style="margin:14px 0 5px">${title}</h3><p class="muted-text">Bedingung: ${conditions}</p><p style="font-size:11px;color:#c5d0dc;line-height:1.7">${reason}</p><h4>Empfohlene Prüfschritte</h4><ol>${steps.map(x=>`<li>${escapeHtml(x)}</li>`).join("")}</ol>${work?`<h4>Bereits erledigt</h4><p class="muted-text">${escapeHtml(work)}</p>`:""}<div class="caution">Sicherheit: Dies ist eine regelbasierte Orientierung, keine echte KI-Auswertung und keine bestätigte Ferndiagnose. Arbeiten an Kraftstoff-Hochdrucksystem, Abgas- und Antriebsstrang nur mit geeigneter Qualifikation und Sicherheitsmaßnahmen durchführen. Bitte Messwerte und konkrete Fehlercodes ergänzen.</div></div>`;
}
document.getElementById("analyze-btn").addEventListener("click",analyzeSymptom);
function escapeHtml(v){return v.replace(/[&<>"']/g,c=>({"&":"&amp;","<":"&lt;",">":"&gt;",'"':"&quot;","'":"&#39;"}[c]));}
const storageKey="m57pro_vehicle_history_v1";
function getEntries(){try{return JSON.parse(localStorage.getItem(storageKey)||"[]")}catch{return[]}}
function renderHistory(){
  const list=document.getElementById("history-list"), entries=getEntries();
  if(!entries.length){list.innerHTML='<div class="empty-state"><b>Noch keine Einträge</b><p>Gespeicherte Reparaturen erscheinen hier auf diesem Gerät.</p></div>';return;}
  list.innerHTML=entries.slice().reverse().map(e=>`<div class="history-entry"><b>${escapeHtml(e.title)}</b><small>${escapeHtml(e.type)} · ${e.date||"Ohne Datum"} · ${e.km?Number(e.km).toLocaleString("de-DE")+" km":"Kilometerstand unbekannt"}</small>${e.notes?`<p>${escapeHtml(e.notes)}</p>`:""}</div>`).join("");
}
document.getElementById("history-form").addEventListener("submit",e=>{
  e.preventDefault();
  const entry={type:document.getElementById("entry-type").value,title:document.getElementById("entry-title").value.trim(),km:document.getElementById("entry-km").value,date:document.getElementById("entry-date").value,notes:document.getElementById("entry-notes").value.trim()};
  const entries=getEntries();entries.push(entry);localStorage.setItem(storageKey,JSON.stringify(entries));e.target.reset();renderHistory();
});
document.getElementById("export-btn").addEventListener("click",()=>{
  const blob=new Blob([JSON.stringify(getEntries(),null,2)],{type:"application/json"});
  const url=URL.createObjectURL(blob),a=document.createElement("a");a.href=url;a.download="m57-pro-fahrzeugakte.json";a.click();URL.revokeObjectURL(url);
});
renderHistory();
if("serviceWorker" in navigator && location.protocol.startsWith("http")) navigator.serviceWorker.register("service-worker.js").catch(()=>{});
