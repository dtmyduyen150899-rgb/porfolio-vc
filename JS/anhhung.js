const name = "Đinh Thị Mỹ Duyên";
const mssv = "89244020101";

document.write(
    "Tôi tên là " + name +
    " – MSSV: " + mssv +
    " sẽ quyết tâm trở thành một anh hùng JS"
);
let level = 1;
let xp = 0;
let skillPoints = 5;
level++;
xp = 150 * (level - 1) + 200;
skillPoints = xp / 10;

document.write(
    "<br>Tôi sẽ là siêu anh hùng JavaScript." +
    "<br>Cấp độ hiện tại của bạn là " + level +
    ", XP: " + xp +
    ", Skill Points: " + skillPoints
);
let strength = 0.6 * skillPoints + 0.1 * xp;
let agility = 0.22 * skillPoints + 0.2 * xp;
let intel = 0.2 * skillPoints + 10 * level;
document.write("<br>Chỉ số strength của bạn là " + strength);
document.write("<br>Chỉ số agility của bạn là " + agility);
document.write("<br>Chỉ số intel của bạn là " + intel);
level++;
xp += 200;
document.write("<br>LEVEL UP! Chúc mừng bạn lên cấp " + level + "! XP +200");
let tenNhap = prompt("Bạn tên gì: ");
if (name === tenNhap) {
    console.log("Chính xác! Bạn có trí nhớ rất tốt! intel +5!");
    intel = intel + 5;
    document.write("<br>Chính xác! Intel +5.");
} else {
    console.log("Tệ thật! Tên chính mình mà không nhớ sao?! intel -5!");
    intel = intel - 5;
    document.write("<br>Tên chưa chính xác. Intel -5.");
}
let luachon = prompt("Chọn phân cấp (a: Chiến binh, b: Sát thủ, c: Thợ săn):");
let phancap = "";
switch (luachon) {
    case "a":
        phancap = "Chiến binh";
        strength += 15;
        agility += 10;
        intel -= 5;
        break;
    case "b":
        phancap = "Sát thủ";
        strength -= 15;
        agility += 10;
        intel += 5;
        break;
    case "c":
        phancap = "Thợ săn";
        strength -= 15;
        agility += 15;
        break;
    default:
        document.write("<br>Lựa chọn phân cấp không hợp lệ.");
}

if (phancap) {
    level++;
    xp = 700;
    document.write(
        "<br>LEVEL UP: Chúc mừng bạn lên cấp " + level +
        "<br>Phân cấp: " + phancap +
        "<br>Strength: " + strength +
        ", Agility: " + agility +
        ", Intel: " + intel +
        "<br>XP hiện tại: " + xp
    );
}
/*========================================================
Trước khi vào trận chiến, cần xem lại các chỉ số của bạn
và xem xét các thông tin của đối thủ.
========================================================*/
level = 5; // Đảm bảo bạn sẽ ở cấp độ 5
var health = level + 100;// Khi lượng máu <= 0 thì bạn sẽ chết
console.log(strength); // Quyết định mức sát thương
console.log(agility); // Quyết định xác suất né đòn
console.log(intel); // Quyết định xác suất chí mạng
/* ========================================================
Rồng Già
——–
Chậm chạp và yếu ớt hơn so với đồng loại, nhưng vẫn rất
nguy hiểm với khả năng phun lửa có thể gây sát thương chí
mạng rất cao
========================================================*/
var dragonHealth = 600;
var dragonStr = 100;
var dragonAgi = 15;
var dragonInt = 80;
var gameContinue = true;
while (gameContinue) {
    // Anh hùng tấn công!
    var heroHit = Math.random() * 100 > dragonAgi;
    if (heroHit) {
        dragonHealth = dragonHealth - strength;
        alert('TRẢM LONG! Bạn gây sát thương ' + strength + ' điểm cho Rồng!');
        var heroCritical = Math.random() * 100 < intel;
        if (heroCritical) {
            dragonHealth = dragonHealth - strength * 2; // Double damage
            alert('CHÍ MẠNG! Bạn gây sát thương chí mạng thêm ' + strength * 2 + ' điểm cho Rồng!');
        }
    } else alert('XÍ HỤT! Rồng đã lượn tránh được đòn tấn công của Bạn!');
    // Rồng tấn công!
    var dragonHit = Math.random() * 100 > agility;
    if (dragonHealth <= 0) {
        // Rồng lên bàn thờ
        gameContinue = false;
        alert('CHIẾN THẮNG!!! Chúc mừng bạn đã chiến thắng!!!');
    } else {
        if (dragonHit) {
            health = health - dragonStr;
            alert('HỎA CẦU! Rồng gây sát thương ' + dragonStr + ' điểm cho Bạn!');
            var dragonCritical = Math.random() * 100 < dragonInt;
            if (dragonCritical) {
                health = health - dragonStr * 2; // Double damage
                alert('CHÍ MẠNG! Rồng gây sát thương chí mạng thêm ' + dragonStr * 2 + ' điểm cho Bạn!');
            }
        } else alert('XÍ HỤT! Bạn đã tránh được đòn tấn công từ Rồng!');
    }
    // Kiểm tra xem Anh Hùng có bị nướng?!
    if (health <= 0) {
        gameContinue = false;
        alert('THẤT BẠI!!! Chúc mừng bạn đã có tên trên menu món tối của Rồng: Hiệp sĩ nướng lá lốt!');
    }
}
