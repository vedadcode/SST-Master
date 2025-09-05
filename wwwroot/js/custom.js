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
    margin: 50
  });


  //insert brand
  $('#insert-brand').on("submit", function(event){  
    event.preventDefault();  
    if($('#name-brand').val() == "")  
    {  
     alert("Name is required");  
    }  
    else if($('#email-brand').val() == '')  
    {  
     alert("Email id is required");  
    }  
    else if($('#phone-brand').val() == '')
    {  
     alert("Phone Number is required");  
    }
    else if($('#Cname').val() == '')
    {  
     alert("Company Name is required");  
    } 
    else if($('#query-brand').val() == '')
    {  
     alert("Query is required");  
    } 
    else  
    {  
     $.ajax({  
      url:"../insert-query",  
      method:"POST",  
      data:$('#insert-brand').serialize(),  
      beforeSend:function(){  
       $('#submit-brand').val("Submitting your Query");  
      },  
      success:function(data){  
       $('#insert-brand')[0].reset();  
       $('#form').modal('hide');
       $('.thanks').modal('show');
      }  
     });  
    }  
  });


  //insert influencer
  $('#insert-influencer').on("submit", function(event){  
    event.preventDefault();  
    if($('#name-influencer').val() == "")  
    {  
     alert("Name is required");  
    }  
    else if($('#email-influencer').val() == '')  
    {  
     alert("Email id is required");  
    }
    else if($('#social').val() == '')
    {  
     alert("Social handle is required");  
    }   
    else if($('#phone-influencer').val() == '')
    {  
     alert("Phone Number is required");  
    }
    else if($('#query-influencer').val() == '')
    {  
     alert("Query is required");  
    } 
    else  
    {  
     $.ajax({  
      url:"../insert-influencer",  
      method:"POST",  
      data:$('#insert-influencer').serialize(),  
      beforeSend:function(){  
       $('#submit-influencer').val("Submitting your Query");  
      },  
      success:function(data){  
       $('#insert-influencer')[0].reset();  
       $('#form2').modal('hide');
       $('.thanks').modal('show');
      }  
     });  
    }  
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

// The function toggles more (hidden) text when the user clicks on "Read more". The IF ELSE statement ensures that the text 'read more' and 'read less' changes interchangeably when clicked on.
$('.moreless-button').click(function () {
  $('.moretext').slideToggle();
  if ($('.moreless-button').text() == "Read more") {
    $(this).text("Read less")
  } else {
    $(this).text("Read more")
  }
});

