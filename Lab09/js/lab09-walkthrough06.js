
// this variable has global scope
var boxClass = 'movingDiv';

function outputBox(num) {
   var box = "<div class='" + boxClass + "' id='div" + num + "'>";
   box += "This is div " + num;
   box += "</div>";
   return box;
}

/* Exercise 9.6 - Debugging events
   Steps 2-6: open DevTools > Sources, open this file, click the line
   number next to the alert() call to set a BREAKPOINT, then hover a box.
   Step 7: the event object "e" tells us which element triggered it.     */
window.addEventListener("load", function () {
    var divs = document.querySelectorAll(".movingDiv");
    for (var i = 0; i < divs.length; i++) {
        divs[i].addEventListener("mouseover", function (e) {
            alert("triggered by " + e.target.id);   // <- put a breakpoint here
        });
    }
});
