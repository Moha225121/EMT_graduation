(() => {
 const SR=window.SpeechRecognition||window.webkitSpeechRecognition,record=document.querySelector('#record'); if(!record)return;
 const state=document.querySelector('#recordState'),preview=document.querySelector('#transcriptPreview'),hidden=document.querySelector('#speechText'),targetHidden=document.querySelector('#speechTarget');let target=document.querySelector('#ClinicalNotes'),recognition,finalText='';
 document.querySelectorAll('.clinical').forEach(x=>x.addEventListener('focus',()=>{target=x;state.textContent=`جاهز للإملاء في حقل: ${x.previousElementSibling?.textContent||x.name}`;}));
 if(!SR){record.disabled=true;state.textContent='التعرّف على الكلام غير مدعوم في هذا المتصفح. يمكنك متابعة الكتابة يدوياً.';}else{
  recognition=new SR();recognition.continuous=true;recognition.interimResults=true;recognition.lang='ar-LY';
  recognition.onstart=()=>{state.textContent='● جارٍ التسجيل... تحدث الآن';record.classList.add('recording');};
  recognition.onresult=e=>{let interim='';for(let i=e.resultIndex;i<e.results.length;i++){const t=e.results[i][0].transcript;if(e.results[i].isFinal)finalText+=t+' ';else interim+=t;}preview.textContent=finalText+interim;if(finalText){target.value=(target.value+' '+finalText).trim();hidden.value=(hidden.value+' '+finalText).trim();targetHidden.value=target.name;finalText='';}};
  recognition.onerror=e=>state.textContent=`حدث خطأ في التعرّف الصوتي: ${e.error}. يمكنك متابعة الكتابة يدوياً.`;
  recognition.onend=()=>{state.textContent='توقف التسجيل. راجع النص وعدّله قبل الحفظ.';record.classList.remove('recording');};record.onclick=()=>{try{recognition.start();}catch{}};document.querySelector('#stop').onclick=()=>recognition.stop();
 }
 document.querySelector('#clearSpeech').onclick=()=>{preview.textContent='معاينة النص المنسوخ';hidden.value='';};
 document.querySelector('#addMedication').onclick=()=>{const box=document.querySelector('#medications'),i=box.children.length,row=document.createElement('div');row.className='row g-2 medication mb-2';const fields=[['Name','اسم الدواء'],['Dosage','الجرعة'],['Frequency','التكرار'],['Duration','المدة'],['Instructions','التعليمات']];fields.forEach(([name,label])=>{const c=document.createElement('div');c.className='col';c.innerHTML=`<input name="Medications[${i}].${name}" class="form-control" placeholder="${label}">`;row.appendChild(c);});box.appendChild(row);};
 document.querySelector('#visitForm').onsubmit=()=>{document.querySelector('#saveVisit').disabled=true;};
})();
