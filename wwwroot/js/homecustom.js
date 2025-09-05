var elements = [];
const element1 = new TypeIt("#myElement", {
    speed: 20,
    deleteSpeed: 15
  })
  
  .type("<span class='whitetext'>Your Vision, Our Expertise.</span>")
  .pause(1000)
  .delete(27)
  .type("<span class='whitetext'>Your Dream, Our Canvas.</span>")
  .pause(1000)
  .delete(23)  
  .type("<span class='whitetext'>Your Inspiration, Our Craftsmanship.</span>")
  .pause(6000)
  .pause(9000)
  .go();

const element2 = new TypeIt("#myElement2", {
    speed: 40,
    deleteSpeed: 20
  })
  
  .type("Innovate or evaporate.<br />")
  .pause(300)
  .delete(23)
  .type("Its Science, not intuition.")
  .pause(1000)
  
  .go();

const element3 = new TypeIt("#myElement3", {
    speed: 40,
    deleteSpeed: 100
  })
  .type("<span class='blacktext'>Numbers dance, charts and graphs align,</span>")
  .pause(3000)
  .type("<span class='blacktext'></br>  In commerce, fortunes intertwine.</span>")
  .pause(6000)
  .go();

const element4 = new TypeIt("#myElement4", {
    speed: 40,
    deleteSpeed: 100
  })
  .type("<span>Our Ingredients. Your Masterpiece.</span>")
  .pause(1000)
  .type("<span class='blacktext'></br> You need to see it, to believe our Techdom.</span>")
  .pause(1000)
  .go();


const element5 = new TypeIt("#myElement5", {
    speed: 40,
    deleteSpeed: 100
  })
  .type(
    "<span>We are magicians. You are our Magic.&nbsp; &nbsp; &nbsp;</span>"
    )
  .pause(1000)
  .type(
    "<span class='whitetext'>Holistic approach to collection endeavors.</span>"
    )
  .pause(4000)
  .go();

const element6 = new TypeIt("#myElement6", {
    speed: 40,
    deleteSpeed: 100
  })
  .type(
    "<span class='blacktext'>Mystery lies between problem & solution.</span>"
    )
  .pause(1000)
  .type(
    "<span class='blacktext'></br> Unveil with us. </span>"
    )
  .pause(1000)
  .go();

const element7 = new TypeIt("#myElement7", {
    speed: 40,
    deleteSpeed: 20
  })
  .type(
    "<span class='blacktext'>Small acts, big impact.</span>"
    )
  .pause(1000)
  .type(
    "<span class='blacktext'></br>Your partner for total collection solutions.</span>"
    )
  .pause(9000)
  .go();

const element8 = new TypeIt("#myElement8", {
    speed: 40,
    deleteSpeed: 100
  })
  .type("<span class='whitetext'>We put in 100% for you & then some more.</span>")
  .pause(1000)
  .type("</br>Your go-to partner for all collection strategy.")
  .pause(1000)
  .go();

const element9 = new TypeIt("#myElement9", {
    speed: 40,
    deleteSpeed: 100
  })
  .type("<span class='blacktext'>The bridge connecting your</span>")
  .pause(1000)
  .type("<span  class='blacktext'></br>businesses and consumers.</span>")
  .pause(1000)
  .go();

elements.push(element1);
elements.push(element2);
elements.push(element3);
elements.push(element4);
elements.push(element5);
elements.push(element6);
elements.push(element7);
elements.push(element8);
elements.push(element9);




$(document).ready(function () {
  // Declare Carousel jquery object
  var owl = $('.owl-carousel');

  // Carousel initialization
  owl.owlCarousel({
    loop: true,
    nav: false,
    items: 1,
    dots: true,
    autoplay: true,
    autoplayTimeout: 8000,
    autoplayHoverPause: false,
    margin: 0
  });

  // Fired before current slide change
  owl.on('change.owl.carousel', function (event) {

  });

  // Fired after current slide has been changed
  var round = 0;
  owl.on('changed.owl.carousel', function (event) {
    console.log(event.page.index);

    var e = elements[event.page.index];
    owl.trigger('stop.owl.autoplay');
    owl.trigger('play.owl.autoplay');

    if (e != undefined) {
      e.reset();
      e.go();
    }

  })

  owl.on('translated.owl.carousel', function (event) {

  });

});



$('.toggle-menu').click(function () {
  $(this).toggleClass('active');
  $('#menu').toggleClass('open');
});

$(document).ready(function () {
  $(".hover").click(function () {
    $(".hover").removeClass("active");
    // $(".tab").addClass("active"); // instead of this do the below 
    $(this).addClass("active");
  });
});


