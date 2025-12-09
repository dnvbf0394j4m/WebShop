$(document).ready(function () {

   
    
        $('.btnCart').click(function () {
            var quality = parseInt( $('.number-cart').val());
            var id = $(this).data('id');
            console.log(id);
            //alert(quality + "" + id);
            $.ajax({
                url: '/ShoppingCart/AddCart',
                type: "POST",
                data: { id:id, quantity:quality },
                success: function (rs) {
                    console.log(rs);
                    if (rs.success) {
                        // Cập nhật số lượng sản phẩm
                        $('#text').text(rs.totalQuantity);
                        $('#text13').text(rs.totalQuantity);

                        console.log("Tổng sản phẩm:", rs.totalQuantity);





                        //// Xóa trùng sản phẩm cũ nếu đã có
                        //$(`tr[data-id="${rs.product.id}"]`).remove();
                        // //Thêm sản phẩm mới vào bảng
                        //var newRow = `
                        //    <tr data-id="${rs.product.id}">
                        //        <td>
                        //            <a><img src='${rs.product.image}' ></a>
                        //            //<div class="inner-box5">
                        //            //    <p>${rs.name}</p>
                        //            //    <span id="money">${rs.price}₫</span>
                        //            //    <span class="gia1"> x ${rs.quantity}</span>
                        //            //    <span class="delete">xóa</span>
                        //            //</div>
                        //        </td>
                        //    </tr>
                        //`;

                        //$('table tbody').append(newRow);

                        ////Cập nhật tổng tiền
                        //$('#price').text(rs.totalQuantity + '₫');

                    }
                    else {
                        alert("That bai")
                    }
                
            }
        })
        })
   
})