(function($){"use strict";$.fn.smartvisionProgressbar=function(options){options=$.extend({animate:!0,animateText:!0},options);var $this=$(this);var $progressBar=$this;var $progressCount=$progressBar.find('.ProgressBar-percentage--count');var $circle=$progressBar.find('.ProgressBar-circle');var percentageProgress=$progressBar.attr('data-progress');var percentageRemaining=(100-percentageProgress);var percentageText=$progressCount.parent().attr('data-progress');var radius=$circle.attr('r');var diameter=radius*2;var circumference=Math.round(Math.PI*diameter);var percentage=circumference*percentageRemaining/100;$circle.css({'stroke-dasharray':circumference,'stroke-dashoffset':percentage});if(options.animate===!0){$circle.css({'stroke-dashoffset':circumference}).animate({'stroke-dashoffset':percentage},3000)}
if(options.animateText==!0){$({Counter:0}).animate({Counter:percentageText},{duration:3000,step:function(){$progressCount.text(Math.ceil(this.Counter)+'%')}})}else{$progressCount.text(percentageText+'%')}};if($('header .navbar_nav li.dropdown ul').length){$('header .navbar_nav li.dropdown').append('<div class="dropdown-btn"><span class="fa fa-angle-down"></span></div>')}
if($('header .navbar_nav li.mega_menu ul').length){$('header .navbar_nav li.mega_menu a.nav-link').append('<span class="fa fa-angle-down"></span>')}
if($('.crt_mobile_menu .navbar_nav li.dropdown ul').length){$('.crt_mobile_menu .navbar_nav li.dropdown').append('<div class="dropdown-btn"><span class="fa fa-angle-down"></span></div>')}
if($('.crt_mobile_menu .navbar_nav li.mega_menu ul').length){$('.crt_mobile_menu .navbar_nav li.mega_menu a.nav-link').append('<span class="fa fa-angle-down"></span>')}
if($('.crt_mobile_menu').length){var mobileMenuContent=$('.header .header_content_collapse .navigation_menu').html();$('.crt_mobile_menu .menu-box .menu-outer').append(mobileMenuContent);var headerButton=$('.header .header_right_content .header-button').prop('outerHTML');if(headerButton){$('.crt_mobile_menu .menu-box .menu-outer').append('<div class="mobile-header-button">'+headerButton+'</div>')}
$('.navbar_togglers').on('click',function(){$('body').toggleClass('crt_mobile_menu-visible')});$('.crt_mobile_menu .menu-backdrop, .crt_mobile_menu .close-btn').on('click',function(){$('body').removeClass('crt_mobile_menu-visible')})}
$(function(){$('.crt_mobile_menu li.dropdown .dropdown-btn').on('click',function(event){event.preventDefault();$(this).toggleClass('open');$(this).parent().find('ul.dropdown-menu').first().toggle(300);$(this).parent().siblings().find('ul.dropdown-menu').hide(200);$(this).parent().find('ul.dropdown-menu').parent().mouseleave(function(){var thisUI=$(this);$('html').click(function(){thisUI.children(".dropdown-menu").hide();thisUI.children("span").removeClass('open');$('html').unbind('click')})})})});$(document).ready(function(){$(".hamburger_menu").click(function(){$(this).toggleClass("is-active")});$('.crt_mobile_menu .menu-backdrop').on('click',function(){$('.hamburger_menu').removeClass('is-active')})});function headerStyle(){if($('body').length){var windowpos=$(window).scrollTop();var siteHeader=$('body');if(windowpos>=250){siteHeader.addClass('fixed-header')}else{siteHeader.removeClass('fixed-header')}}}
$(window).on('scroll',function(){headerStyle()});if($('.prgoress_indicator path').length){var progressPath=document.querySelector('.prgoress_indicator path');var pathLength=progressPath.getTotalLength();progressPath.style.transition=progressPath.style.WebkitTransition='none';progressPath.style.strokeDasharray=pathLength+' '+pathLength;progressPath.style.strokeDashoffset=pathLength;progressPath.getBoundingClientRect();progressPath.style.transition=progressPath.style.WebkitTransition='stroke-dashoffset 10ms linear';var updateProgress=function(){var scroll=$(window).scrollTop();var height=$(document).height()-$(window).height();var progress=pathLength-(scroll*pathLength/height);progressPath.style.strokeDashoffset=progress}
updateProgress();$(window).on('scroll',updateProgress);var offset=250;var duration=550;jQuery(window).on('scroll',function(){if(jQuery(this).scrollTop()>offset){jQuery('.prgoress_indicator').addClass('active-progress')}else{jQuery('.prgoress_indicator').removeClass('active-progress')}});jQuery('.prgoress_indicator').on('click',function(event){event.preventDefault();jQuery('html, body').animate({scrollTop:0},duration);return!1})}
if($('.flexslider').length){$('.flexslider').flexslider({animation:"slide",controlNav:"thumbnails"})}
function smartvision_grid_layout_main(){if($('.grid_layout').length){$('.grid_layout').isotope({layoutMode:'masonry',itemSelector:'.grid_box',transitionDuration:'1s',})}}
$(document).ready(function(){var CurrentUrl=document.URL;var CurrentUrlEnd=CurrentUrl.split('/').filter(Boolean).pop();console.log(CurrentUrlEnd);$(".navbar_nav li a").each(function(){var ThisUrl=$(this).attr('href');var ThisUrlEnd=ThisUrl.split('/').filter(Boolean).pop();if(ThisUrlEnd==CurrentUrlEnd){$(this).closest('.navbar_nav li').addClass('active');$(this).parents('.menu-item-has-children').addClass('active')}})});function smartvision_swiper_options(){var swiperElements=document.querySelectorAll('.swiper-container');swiperElements.forEach(function(swiperElement){var swiperOptions=JSON.parse(swiperElement.getAttribute('data-swiper'));new Swiper(swiperElement,swiperOptions)})}
function smartvision_search_popup(){if($('#search-popup').length){$('.search-toggler').on('click',function(){$('#search-popup').addClass('popup-visible')});$(document).keydown(function(e){if(e.keyCode===27){$('#search-popup').removeClass('popup-visible')}});$('.close-search,.search-popup .overlay-layer').on('click',function(){$('#search-popup').removeClass('popup-visible')})}}
function smartvision_modal_popup(){if($('.modal_popup').length){$('.contact-toggler').on('click',function(){$('.modal_popup').addClass('contact-popup-visible')});$(document).keydown(function(e){if(e.keyCode===27){$('.modal_popup').removeClass('contact-popup-visible')}});$('.close-modal ').on('click',function(){$('.modal_popup').removeClass('contact-popup-visible')})}}
function smartvision_theme_owl_carousel(){if($('.theme_carousel').length){$(".theme_carousel").each(function(index){var $owlAttr={animateOut:'slideOut',animateIn:'slideIn',},$extraAttr=$(this).data("options");$.extend($owlAttr,$extraAttr);$(this).owlCarousel($owlAttr)})}}
$('.owl-carousel').on('initialized.owl.carousel',function(){$('.owl-prev[role="presentation"], .owl-next[role="presentation"]').removeAttr('role');$('.owl-prev').attr('aria-label','السابق');$('.owl-next').attr('aria-label','التالي')});function smartvision_light_box(){if($('.lightbox-image').length){$('.lightbox-image').fancybox({openEffect:'fade',closeEffect:'fade',helpers:{media:{}}})}}
function smartvision_floating_menu(){$(".float_menu_box li").click(function(){if($(this).hasClass("active")){$(".floating_menu_text").removeClass("active")}else{$(".floating_menu_text").removeClass("active");$(this).addClass("active")}});$(".floating_menu_box .close").click(function(){$(".floating_menu_box").addClass("remove_floating")})}
function smartvision_grid_filter_layout(){if($('.project_container').length){$('.project_container').isotope({layoutMode:'masonry',itemSelector:'.project-wrapper',transitionDuration:'1s',})}
if($('.project_filter').length){$('.project_filter').on('click','li',function(){var filterValue=$(this).attr('data-filter');$('.project_container').isotope({filter:filterValue});$('.project_filter li').removeClass('current');$(this).addClass('current')})}}
function smartvision_sidemenu(){if($(".sidemenu_area").length){$('#side_menu_toggle_btn').on('click',function(){$('body').addClass('side_menu_toggled')});$('#side_menu_toggle_btn_close').on('click',function(){$('body').removeClass('side_menu_toggled')})}}
function smartvision_floating_menu_enable(){$(window).scroll(function(){if($(window).scrollTop()>=300){$('body').addClass('floating-menu')}else{$('body').removeClass('floating-menu')}});if($(".float_menu_box").length){$(".float_menu_box .close").on("click",function(){$('body').addClass('floating_close')})}}
function smartvision_swiper_with_tab(){var swiper=new Swiper(".single_swiper_tab",{spaceBetween:30,slidesPerView:4,freeMode:!0,centeredSlides:!1,watchSlidesProgress:!0,breakpoints:{0:{slidesPerView:1,},540:{slidesPerView:1,},768:{slidesPerView:2,},1024:{slidesPerView:3,},1200:{slidesPerView:4,},},});var swiper2=new Swiper(".single_swiper",{spaceBetween:10,centeredSlides:!0,loop:!0,slidesPerView:3,grabCursor:!0,breakpoints:{240:{slidesPerView:1,},540:{slidesPerView:1,},768:{slidesPerView:2,},1024:{slidesPerView:3,},1200:{slidesPerView:3,},},navigation:{nextEl:".swiper-button-next",prevEl:".swiper-button-prev",},thumbs:{swiper:swiper,},})}
    document.addEventListener('DOMContentLoaded', function () { document.querySelectorAll('form').forEach(f => f.setAttribute('novalidate', '')) });
//    (function () {
//        const form = document.querySelector('.form_content form'); if (!form) { console.error('Validation script: form not found. تأكد من وجود form داخل .form_content'); return }
//const successDiv=document.createElement('div');successDiv.className='form-success-msg';successDiv.style.display='none';successDiv.style.marginTop='25px';successDiv.style.textAlign='center';successDiv.style.padding='10px';successDiv.style.backgroundColor='#dcebdb';successDiv.style.border='1px dashed #47a644';successDiv.style.borderRadius='5px';successDiv.style.color='#0d480b';successDiv.style.fontSize='16px';successDiv.style.fontWeight='normal';successDiv.textContent='تم إرسال النموذج بنجاح، شكراً لتواصلك معنا!';form.insertAdjacentElement('afterend',successDiv);function validateField(field){const errorSpan=field.closest('label')?.querySelector('.error-msg')||field.parentElement.querySelector('.error-msg');field.classList.remove('error');if(errorSpan){errorSpan.classList.remove('active');errorSpan.textContent=''}
//if(field.hasAttribute('required')&&!field.value.trim()){if(errorSpan){errorSpan.textContent='هذا الحقل مطلوب';errorSpan.classList.add('active')}
//field.classList.add('error');return!1}
//if(field.type==='email'&&field.value.trim()){const re=/^[^\s@]+@[^\s@]+\.[^\s@]+$/;if(!re.test(field.value.trim())){if(errorSpan){errorSpan.textContent='من فضلك أدخل بريد إلكتروني صحيح';errorSpan.classList.add('active')}
//field.classList.add('error');return!1}}
//return!0}
//form.addEventListener('submit',function(e){e.preventDefault();let isValid=!0;const fields=form.querySelectorAll('input[required], textarea[required]');if(!fields.length){console.warn('Validation script: no required fields found (querySelectorAll returned 0). تأكد أن الحقول تحمل attribute required')}
//    fields.forEach(function (f) { const ok = validateField(f); if (!ok) isValid = !1 }); successDiv.style.display = 'none'; if (isValid) { console.log('Validation script: form is valid — يمكنك الإرسال الآن'); successDiv.style.display = 'block'; successDiv.textContent = 'تم إرسال النموذج بنجاح، شكراً لتواصلك معنا!'; form.reset(); setTimeout(() => { successDiv.style.display = 'none' }, 4000) } else { console.log('Validation script: form contains errors') }
//}); form.addEventListener('input', function (e) { const target = e.target; if (!target.matches('input[required], textarea[required]')) return; validateField(target) }); form.addEventListener('blur', function (e) { const target = e.target; if (!target.matches('input[required], textarea[required]')) return; validateField(target) }, !0); console.log('Validation script: initialized for form', form)
    //    })();
    (function () {
        const form = document.querySelector('.form_content form');
        if (!form) {
            return;
        }

        // 🔹 تعطيل جميع أنواع التحقق الافتراضي

        // 1. تعطيل HTML5 validation
        form.setAttribute('novalidate', 'true');
        form.noValidate = true;

        // 2. تعطيل jQuery Validation Unobtrusive (لـ ASP.NET)
        if (window.$ && $.validator && $.validator.unobtrusive) {
            $.validator.unobtrusive.parse = function () { };
            $.validator.unobtrusive.adapters = [];
        }

        // 3. تعطيل jQuery Validation بالكامل
        if (window.$ && $.validator) {
            $.validator.setDefaults({
                ignore: "*",
                onsubmit: true,
                onfocusout: false,
                onkeyup: false,
                onclick: false
            });

            // تعطيل التحقق للحقول الفردية
            $.each($.validator.methods, function (key, value) {
                $.validator.methods[key] = function () { return true; };
            });

        }

        // 4. تعطيل أي event listeners للتحقق المخصص
        const disableFieldValidation = function (field) {
            field.addEventListener('invalid', function (e) {
                e.preventDefault();
                e.stopImmediatePropagation();
            });

            // إزالة أي attributes للتحقق
            field.removeAttribute('required');
            field.removeAttribute('pattern');
            field.removeAttribute('min');
            field.removeAttribute('max');
            field.removeAttribute('minlength');
            field.removeAttribute('maxlength');
        };

        // تطبيق على جميع الحقول
        form.querySelectorAll('input, select, textarea').forEach(field => {
            disableFieldValidation(field);
        });

        // 5. منع أي تحقق عند الإرسال
        const originalSubmit = HTMLFormElement.prototype.submit;
        HTMLFormElement.prototype.submit = function () {
            return true;
        };

        // 6. تعطيل أي div رسائل قديم (في حال وُجد)
        const oldMsg = document.querySelector('.form-success-msg, .validation-summary-errors, .field-validation-error');
        if (oldMsg) {
            oldMsg.remove();
        }

        // 7. إعداد Toastr (إن لم يكن معدًا مسبقًا)
        if (typeof toastr !== 'undefined') {
            toastr.options = {
                "closeButton": true,
                "progressBar": true,
                "positionClass": "toast-top-center",
                "timeOut": "5000",
                "rtl": true // لأن المحتوى عربي
            };
        }

        // 8. 🔹 التعامل مع TempData["Message"] - نسخة محسنة
        function displayTempDataMessages() {

            // الطريقة 1: عنصر مخفي برسالة من السيرفر
            const serverMessage = document.getElementById('serverMessage');
            if (serverMessage) {
                const message = serverMessage.textContent || serverMessage.dataset.message || serverMessage.getAttribute('data-message');
                if (message && message.trim() !== '') {
                    console.log('📨 TempData message found:', message);
                    if (typeof toastr !== 'undefined') {
                        toastr.success(message);
                    } else {
                        showCustomNotification(message, 'success');
                    }
                    // مسح الرسالة بعد عرضها
                    serverMessage.remove();
                }
            }

            // الطريقة 2: البحث في أي عنصر يحتوي على رسائل TempData
            const tempDataElements = document.querySelectorAll('[data-tempdata], [data-message], .temp-data-message, .alert, .message');
            tempDataElements.forEach(element => {
                const message = element.textContent || element.dataset.message || element.getAttribute('data-message');
                if (message && message.trim() !== '' && !message.includes('{{') && !message.includes('}}')) {
                    console.log('📨 Additional TempData message found:', message);
                    if (typeof toastr !== 'undefined') {
                        const messageType = element.classList.contains('alert-danger') ? 'error' : 'success';
                        if (messageType === 'error') {
                            toastr.error(message);
                        } else {
                            toastr.success(message);
                        }
                    } else {
                        const messageType = element.classList.contains('alert-danger') ? 'error' : 'success';
                        showCustomNotification(message, messageType);
                    }
                    element.remove();
                }
            });

            // الطريقة 3: البحث عن رسائل في عناصر مخفية
            const hiddenMessages = document.querySelectorAll('input[type="hidden"][value*="Message"], [style*="display: none"]');
            hiddenMessages.forEach(element => {
                const message = element.value || element.textContent || element.dataset.message;
                if (message && message.trim() !== '' && message.length < 500) { // تجنب النصوص الطويلة
                    console.log('📨 Hidden TempData message found:', message);
                    if (typeof toastr !== 'undefined') {
                        toastr.info(message);
                    } else {
                        showCustomNotification(message, 'info');
                    }
                    element.remove();
                }
            });
        }

        // 9. عرض رسائل TempData فور تحميل الصفحة
        setTimeout(() => {
            displayTempDataMessages();
        }, 100);

        // 10. استبدال رسالة النجاح داخل الصفحة بـ Toastr فقط
        form.addEventListener('submit', function (e) {
            e.preventDefault();
            e.stopImmediatePropagation();


            // إنشاء FormData لإرسال البيانات
            const formData = new FormData(form);

            // إرسال البيانات باستخدام AJAX
            fetch(form.action, {
                method: form.method,
                body: formData,
                headers: {
                    'X-Requested-With': 'XMLHttpRequest'
                }
            })
                .then(response => {
                    if (response.ok) {
                        // نجاح الإرسال - عرض رسالة النجاح
                        if (typeof toastr !== 'undefined') {
                            toastr.success('تم إرسال النموذج بنجاح، شكراً لتواصلك معنا!');
                        } else {
                            showCustomNotification('تم إرسال النموذج بنجاح، شكراً لتواصلك معنا!', 'success');
                        }

                        // إعادة تحميل الصفحة للحصول على أي TempData جديد من السيرفر
                        setTimeout(() => {
                            window.location.reload();
                        }, 2000);

                    } else {
                        // في حالة خطأ
                        if (typeof toastr !== 'undefined') {
                            toastr.error('حدث خطأ أثناء إرسال النموذج');
                        } else {
                            showCustomNotification('حدث خطأ أثناء إرسال النموذج', 'error');
                        }
                    }
                })
                .catch(error => {
                    console.error('Error:', error);
                    if (typeof toastr !== 'undefined') {
                        toastr.error('حدث خطأ في الشبكة');
                    } else {
                        showCustomNotification('حدث خطأ في الشبكة', 'error');
                    }
                });

            form.reset();
        });

        // 11. دالة بديلة لعرض الإشعارات إذا لم يكن toastr متاحًا
        function showCustomNotification(message, type = 'success') {
            const colors = {
                success: '#28a745',
                error: '#dc3545',
                info: '#17a2b8',
                warning: '#ffc107'
            };

            const notification = document.createElement('div');
            notification.style.cssText = `
            position: fixed;
            top: 20px;
            left: 50%;
            transform: translateX(-50%);
            background: ${colors[type] || colors.success};
            color: white;
            padding: 15px 20px;
            border-radius: 5px;
            z-index: 10000;
            font-family: Arial, sans-serif;
            font-size: 14px;
            box-shadow: 0 4px 12px rgba(0,0,0,0.15);
            max-width: 400px;
            text-align: center;
        `;
            notification.textContent = message;
            notification.className = `custom-notification ${type}`;

            document.body.appendChild(notification);

            setTimeout(() => {
                if (notification.parentNode) {
                    notification.parentNode.removeChild(notification);
                }
            }, 5000);
        }

        // 12. إضافة MutationObserver لتعطيل أي تحقق يضاف ديناميكياً
        const observer = new MutationObserver(function (mutations) {
            mutations.forEach(function (mutation) {
                mutation.addedNodes.forEach(function (node) {
                    if (node.nodeType === 1) {
                        if (node.matches && node.matches('input, select, textarea')) {
                            disableFieldValidation(node);
                        }
                        if (node.querySelectorAll) {
                            node.querySelectorAll('input, select, textarea').forEach(field => {
                                disableFieldValidation(field);
                            });
                        }
                    }
                });
            });
        });

        observer.observe(form, {
            childList: true,
            subtree: true
        });


    })();

    $(".custom-select").each(function () { var classes = $(this).attr("class"), id = $(this).attr("id"), name = $(this).attr("name"); var template = '<div class="' + classes + '">'; template += '<span class="custom-select-trigger">' + $(this).attr("placeholder") + '</span>'; template += '<div class="custom-options">'; $(this).find("option").each(function () { template += '<span class="custom-option ' + $(this).attr("class") + '" data-value="' + $(this).attr("value") + '">' + $(this).html() + '</span>' }); template += '</div></div>'; $(this).wrap('<div class="custom-select-wrapper"></div>'); $(this).hide(); $(this).after(template) }); $(".custom-option:first-of-type").hover(function () { $(this).parents(".custom-options").addClass("option-hover") }, function () { $(this).parents(".custom-options").removeClass("option-hover") }); $(".custom-select-trigger").on("click", function () { $('html').one('click', function () { $(".custom-select").removeClass("opened") }); $(this).parents(".custom-select").toggleClass("opened"); event.stopPropagation() }); $(".custom-option").on("click", function () { $(this).parents(".custom-select-wrapper").find("select").val($(this).data("value")); $(this).parents(".custom-options").find(".custom-option").removeClass("selection"); $(this).addClass("selection"); $(this).parents(".custom-select").removeClass("opened"); $(this).parents(".custom-select").find(".custom-select-trigger").text($(this).text()) }); $(function () {
        var pg_links = $(".pg-link"), h_elm = $("#m-pg-link"), curr = 5, _this, _class, _id, __this, _num, i = 0; function changeNumbers(flag) {
            if ((curr > 2 && flag == 0) || flag) {
                if (curr == 1) { curr = 2; h_elm.removeClass("left"); return }
$(pg_links).each(function(){__this=$(this).find("span");_num=parseInt(__this.text());if(flag)_num+=1;else _num-=1;++i;pg_links.addClass("s-hide");__this.text(_num);setTimeout(function(){pg_links.removeClass("s-hide")},150);if(i==2)curr=_num});i=0}else{if(curr==2&&flag==0){curr=1;h_elm.addClass("left")}}}
function changeLinks(){_this=$(this);_class=_this.attr("class").trim().toLowerCase();if(_class=="arrow"){_id=_this.attr("id").trim().toLowerCase();if(_id=="l-arrow")changeNumbers(0);else changeNumbers(1)}else{if(parseInt(_this.text().trim())<curr)changeNumbers(0);else changeNumbers(1)}}
$(".pg-link,.arrow").on("click",changeLinks)});jQuery(window).on('load',function(){(function($){smartvision_grid_layout_main();smartvision_search_popup();smartvision_swiper_with_tab();smartvision_grid_filter_layout();smartvision_light_box();smartvision_modal_popup();smartvision_theme_owl_carousel();smartvision_sidemenu();smartvision_floating_menu_enable();smartvision_floating_menu();smartvision_swiper_options()})(jQuery)})})(jQuery)