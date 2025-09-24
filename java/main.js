$(document).ready(function () {
    const API_URL = 'https://api.chucknorris.io/jokes/';
    var categories = "";

    $.ajax({
        url: API_URL + "categories",
        type: 'GET',
        success: function (res) {
            $.each(res, function (index, Value) {
                var category = "<div class= 'card'>";
                category += "<div class='card-body'>";
                category += "<h5 class='card-title'>" + Value + "</h5>";
                category += "<a href='#' class='btn btn-primary' onclick=getJoke('" + Value + "')>Get Joke</a>";
                category += "</div></div>";
                categories += category;
            })
            $('#contenedor').html(categories);
        }
    });
    })