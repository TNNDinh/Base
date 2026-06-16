/**
 * Import function triggers from their respective submodules:
 *
 * const {onCall} = require("firebase-functions/v2/https");
 * const {onDocumentWritten} = require("firebase-functions/v2/firestore");
 *
 * See a full list of supported triggers at https://firebase.google.com/docs/functions
 */
const functions = require("firebase-functions/v1");
const admin = require("firebase-admin");
admin.initializeApp(functions.config().firebase);

const {onRequest} = require("firebase-functions/v2/https");
const logger = require("firebase-functions/logger");

exports.checkEmailExists = functions.https.onCall(async (res) => {
  var result = await admin.auth().getUserByEmail(res).then((userRecord) => userRecord.toJSON()).catch((userRecord) => false);
  return {uid: result.uid};
});

//Test
// exports.scheduleTest = functions.pubsub.schedule("* * * * *")
    // .timeZone("Africa/Abidjan")
    // .onRun(async (context) => {
      // await openLuckyDraw();
    // });

//Mở dungeon vào thứ 3 hàng tuần
//exports.scheduleOpenDungeon = functions.pubsub.schedule("30,00 * * * *")
exports.scheduleOpenDungeon = functions.pubsub.schedule("0 0 * * 2")
    .timeZone("Africa/Abidjan")
    .onRun(async (context) => {
      await openDungeon();
    });

//Đóng dungeon vào chủ nhật hàng tuần
//exports.scheduleCloseDungeon = functions.pubsub.schedule("25,55 * * * *")
exports.scheduleCloseDungeon = functions.pubsub.schedule("0 0 * * 0")
    .timeZone("Africa/Abidjan")
    .onRun(async (context) => {
      await closeDungeon();
    });

//Open dungeon
async function openDungeon() {
  const db = admin.firestore();
  await db.collection("Events")
  .doc("Dungeon").get().then(async (dungeonData) => {
	var seasonOrder = parseInt(dungeonData.data().EventCustomValues) + 1;
	await admin.firestore().collection("Events")
	.doc("Dungeon").update({EventId: generateUniqueFirestoreId(), IsOpen: true, EventCustomValues: seasonOrder.toString()});
  });
  console.log("Open dungeon ok!");
};

//Close dungeon
async function closeDungeon() {
  const db = admin.firestore();
  await admin.firestore().collection("Events")
  .doc("Dungeon").update({IsOpen: false});
  console.log("Close dungeon ok!");
};

//Mở lucky draw vào thứ 2 hàng tuần
exports.scheduleOpenLuckyDraw = functions.pubsub.schedule("0 0 * * 1")
    .timeZone("Africa/Abidjan")
    .onRun(async (context) => {
      await openLuckyDraw();
    });

//Đóng lucky draw vào chủ nhật hàng tuần
exports.scheduleCloseLuckyDraw = functions.pubsub.schedule("0 0 * * 0")
    .timeZone("Africa/Abidjan")
    .onRun(async (context) => {
      await closeLuckyDraw();
    });

//Open lucky draw
async function openLuckyDraw() {
  const db = admin.firestore();
  await db.collection("Events")
  .doc("LuckyDraw").get().then(async (dungeonData) => {
	var templateId = parseInt(dungeonData.data().EventCustomValues) + 1;
	if (templateId > 14) {
		templateId = 1;
	}
	await admin.firestore().collection("Events")
	.doc("LuckyDraw").update({EventId: generateUniqueFirestoreId(), IsOpen: true, EventCustomValues: templateId.toString()});
  });
  console.log("Open luck draw ok!");
};

//Close lucky draw
async function closeLuckyDraw() {
  const db = admin.firestore();
  await admin.firestore().collection("Events")
  .doc("LuckyDraw").update({IsOpen: false});
  console.log("Close lucky draw ok!");
};

function generateUniqueFirestoreId() {
  // Alphanumeric characters
  const chars =
    'ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789';
  let autoId = '';
  for (let i = 0; i < 26; i++) {
    autoId += chars.charAt(Math.floor(Math.random() * chars.length));
  }

  return autoId;
}

//Auto delete global message
exports.autoDeleteGlobalMessage = functions.pubsub.schedule("00 00,08,16 * * *")
    .timeZone("Africa/Abidjan")
    .onRun(async (context) => {
      const db = admin.firestore();
      
      // Lấy toàn bộ snapshot của collection
      const snapshot = await db.collection("ChatBox")
          .doc("GlobalMessage")
          .collection("vi")
          .get();
      
      // Nếu số lượng documents lớn hơn 50
      if (snapshot.size > 50) {
        // Lấy 25 documents đầu tiên
        const docsToDelete = await db.collection("ChatBox")
            .doc("GlobalMessage")
            .collection("vi")
            .orderBy('__name__') // Đảm bảo thứ tự ổn định của documents
            .limit(25)
            .get();

        const batch = db.batch();

        // Xóa 25 document đầu tiên
        docsToDelete.forEach(doc => {
          batch.delete(doc.ref);
        });
        
        // Thực hiện việc xóa
        await batch.commit();
      }
    });
	
	
//=============================== ARENA ==================================
//Mở arena vào thứ 6 hàng tuần
//exports.scheduleOpenArena = functions.pubsub.schedule("* * * * *")
exports.scheduleOpenArena = functions.pubsub.schedule("0 0 * * 5")
    .timeZone("Africa/Abidjan")
    .onRun(async (context) => {
      await openArena();
    });

//Đóng arena vào thứ 4 hàng tuần
exports.scheduleCloseArena = functions.pubsub.schedule("0 0 * * 3")
    .timeZone("Africa/Abidjan")
    .onRun(async (context) => {
      await closeArena();
    });
	
//Open arena
async function openArena() {
  const db = admin.firestore();
  await db.collection("Events")
  .doc("Arena").get().then(async (arenaData) => {
	var oldString = arenaData.data().EventCustomValues.split(",");
	var lastIdList = arenaData.data().LastIdList;
	
	var arr = ["21","22","23","24","25","26","27","29","30","31","33","35","36","37","38","39","40","41","41","43","44","45","46","2000","2001","2002","2004","2005","2006","2007","2011"];
	var oldId = oldString[1];
	var idResult = oldId;
	
	var resultArray = lastIdList ? arr.filter(item => !lastIdList.split(",").includes(item)) : arr;
	if(resultArray.length == 0)
	{
		resultArray = arr;
		lastIdList = "";
	}
	
	while(oldId == idResult)
	{
		idResult = resultArray[Math.floor(Math.random() * resultArray.length)];
	}
	
	lastIdList = (lastIdList ? lastIdList : "") + idResult + ",";
	
	await admin.firestore().collection("Events")
	.doc("Arena").update({EventId: generateUniqueFirestoreId(), IsOpen: true, EventCustomValues: "1," + idResult, LastIdList: lastIdList});
  });
  console.log("Open arena ok!");
};

//Close arena
async function closeArena() {
  const db = admin.firestore();
  await admin.firestore().collection("Events")
  .doc("Arena").update({IsOpen: false});
  console.log("Close arena ok!");
};
//=========================== TRAVEL =================================

//Mở vào thứ 4 hàng tuần
exports.scheduleOpenTravel = functions.pubsub.schedule("0 0 * * 3")
//exports.scheduleOpenTravel = functions.pubsub.schedule("0,15,30,45 * * * *")
    .timeZone("Africa/Abidjan")
    .onRun(async (context) => {
      await openTravelNpc();
      await openTravelGacha();
    });

//Đóng vào thứ 3 hàng tuần
exports.scheduleCloseTravel = functions.pubsub.schedule("0 0 * * 2")
    .timeZone("Africa/Abidjan")
    .onRun(async (context) => {
      await closeTravelNpc();
      await closeTravelGacha();
    });

//Open Travel Npc
async function openTravelNpc() {
  const db = admin.firestore();
  await db.collection("Events")
  .doc("TravelNpc").get().then(async (travelData) => {
	await admin.firestore().collection("Events")
	.doc("TravelNpc").update({EventId: generateUniqueFirestoreId(), IsOpen: true});
  });
  console.log("Open TravelNpc ok!");
};

//Open Travel Gacha
async function openTravelGacha() {
  const db = admin.firestore();
  await db.collection("Events")
  .doc("TravelGacha").get().then(async (travelData) => {
	await admin.firestore().collection("Events")
	.doc("TravelGacha").update({EventId: generateUniqueFirestoreId(), IsOpen: true});
  });
  console.log("Open TravelNpc ok!");
};

//Close travel npc
async function closeTravelNpc() {
  const db = admin.firestore();
  await admin.firestore().collection("Events")
  .doc("TravelNpc").update({IsOpen: false});
  console.log("Close TravelNpc ok!");
};

//Close travel gacha
async function closeTravelGacha() {
  const db = admin.firestore();
  await admin.firestore().collection("Events")
  .doc("TravelGacha").update({IsOpen: false});
  console.log("Close TravelGacha ok!");
};
//=======================================================================