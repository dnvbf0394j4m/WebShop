//var hi = document.querySelectorAll(".muadi");
//var cartContainer = document.querySelector("tbody");

//function cart() {
//  hi.forEach((values, index) => {
//    var parent = values.parentElement.parentElement;

//    values.addEventListener("click", (e) => {
//      e.preventDefault();

//      var box = parent.querySelector(".box");
//      var images = box.querySelector(".inner-images1");
//      var innerimages = images.querySelector("img").src;
//      var chu = box.querySelector(".chu").innerHTML.trim();
//      var price = box.querySelector(".price").innerHTML;

//      addcart(innerimages, chu, price);
//      total();
//    });
//  });
//}

//// HÀM THÊM SẢN PHẨM
//function addcart(innerimages, chu, price) {
//  let coincident = cartContainer.querySelectorAll("tr");

//  for (var i = 0; i < coincident.length; i++) {
//    let td = coincident[i].querySelector("td");
//    let box = td.querySelector(".inner-box5");
//    let text12 = box.querySelector(".inner-box5 .haha").innerHTML;
//    text12.trim();

//    if (text12 == chu) {
//      let gia1 = td.querySelector(".gia1").innerHTML;
//      let omay = parseInt(gia1.slice(2, 5));
//      let gia2 = td.querySelector(".gia1").innerHTML = ` x ${++omay}`;

//      // Cập nhật data-count đúng cách
//      let currentCount = parseInt(td.parentElement.getAttribute("data-count"));
//    //   console.log(currentCount)
//      td.parentElement.setAttribute("data-count", currentCount + 1);

//      return;
//    }
//  }

//  var ol = `<td><a href="#"><img src='${innerimages}' alt=""></a><div class="inner-box5"> <p class="haha">${chu}</p> <span id="money">${price}</span><span class="gia1"> x 1</span><span class="delete">xóa</span> </div></td>`;
//  var create = document.createElement("tr");
//  create.innerHTML = ol;
//  create.setAttribute("data-count", 1); // Khởi tạo data-count
//  cartContainer.append(create);
//}

//// HÀM TÍNH TỔNG SẢN PHẨM
//function total() {
//  var tr = cartContainer.querySelectorAll("tr");
//  var tong = 0;

//  tr.forEach((item, index) => {
//    var td = item.querySelector("td");
//    var innerbox = td.querySelector(".inner-box5");
//    var money1 = innerbox.querySelector("#money").innerHTML;
//    var tatoo = parseInt(money1) * 1000;

//    let omay = parseInt(item.getAttribute("data-count"));

//    tong += tatoo * omay;
//  });
//  console.log(tong)
//  var price = document.querySelector("#price").innerHTML = `${tong.toLocaleString('de-DE')}₫`;
//  delete1();
//  updateCartCount(); // Cập nhật số lượng sản phẩm trong giỏ hàng
//}

//// HAM XOA SAN PHAM
//function delete1() {
//  const box7 = cartContainer.querySelectorAll("tr");
//  box7.forEach((item, index) => {
//    const td = item.querySelector("td");
//    const innerbox = td.querySelector(".inner-box5");
//    const remo = innerbox.querySelector(".delete");

//    remo.addEventListener("click", (e) => {
//      let dele = e.target;
//      const tr = dele.parentElement.parentElement.parentElement;

//      tr.remove();
//      total();
//    });
//  });
//}

//// Cập nhật số lượng sản phẩm trong giỏ hàng
//function updateCartCount() {
//  // Tính tổng số lượng các mặt hàng
//  var totalItemCount = 0;
//  var tr = cartContainer.querySelectorAll("tr");
//  tr.forEach(item => {
//    totalItemCount += parseInt(item.getAttribute("data-count"));
//    console.log(totalItemCount)
//    console.log("-----------------------")
//  });
//  console.log(totalItemCount)
//  // Hiển thị tổng số lượng
//  document.querySelector(".container7 .static .box5 .text #text").innerHTML = totalItemCount;
//  document.getElementById("text13").innerHTML=totalItemCount

//}

//cart();


function loadNumberCart() {
    $.ajax({
        url: '/ShoppingCart/GetnumberCart',
        method: "GET",
        success: function (rs) {
            if (rs.success) {
                $('#text13').text(rs.totalQuantity);
                console.log("thanh cong chua em");
            }
        }
    })
}


    window.addEventListener('pageshow', function (event) {
        if (typeof loadNumberCart === "function") {
        loadNumberCart();
        }
    });


$(document).ready(function () {
    loadNumberCart();
});
function loadCart() {
    $.ajax({
        url: '/ShoppingCart/GetCart',
        method: 'GET',
        success: function (rs) {
            if (rs.success) {
                $('#text').text(rs.totalQuantity);
                $('#price').text(rs.totalPrice + '₫');
               
                // Xóa toàn bộ giỏ cũ
                $('table tbody#cart-Display').empty();

                // Duyệt từng sản phẩm và render
                rs.items.forEach(item => {
                    const newRow = `
                        <tr data-id="${item.id}">
                            <td>
                                <a href="/DetailProduct/${item.id}"><img src="${item.image}" alt=""></a>
                                <div class="inner-box5">
                                    <p>${item.name}</p>
                                    <span class="price">${item.price}₫</span>
                                    <span class="gia1"> x ${item.quantity}</span>
                                    <span class="delete" data-id="${item.id}">xóa</span>
                                </div>
                            </td>
                        </tr>
                    `;
                    $('table tbody#cart-Display').append(newRow);
                });
            }
        },
        error: function () {
            console.log('Không thể lấy giỏ hàng.');
        }
    });
}


let menu =document.querySelector(".cart")

menu.addEventListener("click",()=>{
    const okse= document.querySelector(".okse")
    console.log(okse)
    okse.style.width='100%'
      const container7= okse.querySelector(".okse .container7")
      container7.style.opacity='1'
      container7.style.right='0px'
    // Load giỏ hàng khi mở
    loadCart();
})

const close1 =document.querySelector(".close")
close1.addEventListener("click",()=>{
  const okse= document.querySelector(".okse")
    console.log(okse)
    okse.style.width='0'
      const container7= okse.querySelector(".okse .container7")
      container7.style.opacity='0'
      container7.style.right='-600px'

})


