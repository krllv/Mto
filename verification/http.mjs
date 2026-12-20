import assert from 'node:assert/strict';
async function call(path,method="GET",body,status=200){
 const res=await fetch("http://127.0.0.1:5187/api/"+path,{method,headers:{"Content-Type":"application/json"},body:JSON.stringify(body)});
 const text=await res.text();
 assert.equal(res.status,status,path+" "+text.slice(0,200));
 return text && JSON.parse(text);
}
const ids={};
const tag=Date.now().toString();
async function test(key,fields,update){
 const row=await call(key,"POST",fields,201);
 ids[key]=row.id;
 const path=key+"/"+row.id;
 assert.equal((await call(path)).id,row.id);
 assert.ok((await call(key)).some(x=>x.id===row.id));
 const changed=await call(path,"PUT",{...row,...update});
 for(const k in update)assert.equal(changed[k],update[k]);
 console.log(key,"OK");
}
try{
await test("Rooms",{number:tag,building:"A",capacity:3},{capacity:5});
await test("Categories",{name:"Компьютеры",description:"ПК"},{description:"ПК и ноутбуки"});
await test("Employees",{fullName:"Тест",position:"Инженер",email:"a@example.org"},{position:"Лаборант"});
await test("Products",{name:"Тест",version:"1",licenseType:"MIT"},{version:"2"});
const asset={name:"ПК",inventoryNumber:tag,condition:1,categoryId:ids.Categories,responsibleEmployeeId:ids.Employees};
await test("Assets",asset,{condition:0});
await call("Assets","POST",asset,409);
await call("Categories/"+ids.Categories,"DELETE",undefined,409);
await test("Installations",{assetId:ids.Assets,softwareProductId:ids.Products,installedAt:"2026-09-10",status:"Активно"},{status:"Удалено"});
const move={assetId:ids.Assets,toRoomId:ids.Rooms,transferDate:"2026-09-11",reason:"Установка"};
await test("Transfers",move,{reason:"Занятия"});
assert.equal((await call("Assets/"+ids.Assets)).roomId,ids.Rooms);
await call("Transfers","POST",move,409);
}finally{
 for(const key of Object.keys(ids).reverse()){
 const path=key+"/"+ids[key];
 await call(path,"DELETE",undefined,204);
 await call(path,"GET",undefined,404);
 if(key==="Transfers")assert.equal((await call("Assets/"+ids.Assets)).roomId,null);
 }
}
console.log("CRUD OK");
