$(document).ready(function () {
      $('#btn').click(function () {
            var city = $('.input-city').val();
            const apiKey = 'eabab65e54b94dd09c0223613251109';
            const url = `https://api.weatherapi.com/v1/current.json?key=${apiKey}&q=${city}&lang=es`;
            alert('Ciudad: ' + city);

            $.getJSON(url, function (data) {
                  console.log(data);
            })

      });
});

