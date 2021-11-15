namespace Light.Easy.Cable.BusinessLogic.Profiles
{
    using AutoMapper;
    using Light.Easy.Cable.Domain.Model;
    using Light.Easy.Domain.Common;
    using Light.Easy.Models.DTO.Booking;
    using Microsoft.AspNetCore.Http;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Text;

    public class OrderProfile : Profile
    {
        public OrderProfile()
        {
            this.CreateMap<DeliveryAddress, Light.Easy.Domain.Shared.Models.Address>()
                .ForMember(dst => dst.City, src => src.MapFrom(s => s.postalAddress.City))
                .ForMember(dst => dst.Zip, src => src.MapFrom(s => s.postalAddress.Zip))
                .ForMember(dst => dst.Street, src => src.MapFrom(s => s.postalAddress.Street))
                .ForMember(dst => dst.Nr, src => src.MapFrom(s => s.postalAddress.Nr))
                .ReverseMap();

            this.CreateMap<CustomerDTO, Address>()
                .ForMember(dst => dst.Zip, src => src.MapFrom(s => s.Address.Zip))
                .ForMember(dst => dst.City, src => src.MapFrom(s => s.Address.City))
                .ForMember(dst => dst.Street, src => src.MapFrom(s => s.Address.Street))
                .ForMember(dst => dst.Nr, src => src.MapFrom(s => s.Address.Nr))
                .ReverseMap();

            this.CreateMap<CustomerDTO, NameSalutation>()
                .ForMember(dst => dst.salutation, src => src.MapFrom(s => s.Salutation == Easy.Domain.Common.Enums.ESalutation.male ? "Herr" : "Frau"))
                .ForMember(dst => dst.firstName, src => src.MapFrom(s => s.Firstname))
                .ForMember(dst => dst.lastName, src => src.MapFrom(s => s.Surname))
                .ReverseMap();

            this.CreateMap<CustomerDTO, Customer>()
                .ForPath(dst => dst.person.name, src => src.MapFrom(s => s))
                .ForPath(dst => dst.billing.billingAddress.name, src => src.MapFrom(s => s))

                .ForPath(dst => dst.billing.accountHolder.name, src => src.MapFrom(s => s))
                .ForPath(dst => dst.billing.accountHolder.email, src => src.MapFrom(s => s.Email))

                .ForPath(dst => dst.billing.payment.iban, src => src.MapFrom(s => s.Payment.iban))
                .ForPath(dst => dst.billing.payment.mandateType, src => src.MapFrom(s => "PAPER"))

                .ForPath(dst => dst.person.email, src => src.MapFrom(s => s.Email))
                .ForPath(dst => dst.person.birthday, src => src.MapFrom(s => s.Birthday.Value.ToString(Defaults.DefaultDateFormatIso)))
                .ForPath(dst => dst.person.phoneNumbers.callBackTime, src => src.MapFrom(s => string.IsNullOrEmpty(s.Delivery.callbackTime) || s.Delivery.callbackTime == "0:0" ? "No Time for Call" : s.Delivery.callbackTime))

                .ForPath(dst => dst.delivery.deliveryDate, src => src.MapFrom(s => s.Delivery.deliveryDate.Value.ToString(Defaults.DefaultDateFormatIso)))
                .ReverseMap();

            this.CreateMap<OrderDTO, OrderBase>()
                 //.ForMember(dst => dst.order.cable.vendorIdentification.vendorVpkn, src => src.MapFrom(s => httpContextAccessor.HttpContext.User.Claims.First(x => x.Type == EasyClaimTypes.Dealer.Vpkn).Value))
                 // Customer and Names
                 .ForPath(dst => dst.order.cable.Private.customer, src => src.MapFrom(s => s.Customer))
                 // Addresses
                 .ForPath(dst => dst.order.cable.Private.customer.billing.accountHolder.address, src => src.MapFrom(s => s.Customer))
                 .ForPath(dst => dst.order.cable.Private.customer.delivery.deliveryAddress, src => src.MapFrom(s => s.Customer.Delivery.address))
                 .ForPath(dst => dst.order.cable.Private.selection, src => src.MapFrom(s => new Selection()
                 {
                     portfolio = new List<Element>() { }
                     //v.g. this is the old code lets keep it fo refference e.g. maybe selected="user" is not correct
                     //in step print is different
                     //it turns out we have never actually activated any kabel+tv contracts in prod like  ever!
                     //portfolio = new List<ElementsOptions>() {
                     //    new ElementsOptions(){
                     //        metaname = order.productId,
                     //        selected = "user",
                     //        available = true,
                     //        prices = answerAvailability.products.Where(x=>x.productId == order.productId).First().prices,
                     //        //elements = answerAvailability.products.Where(x=>x.productId == order.productId).First().elements
                     //    }
                     //}
                 }))

                 .ForPath(dst => dst.order.agreements, src => src.MapFrom(s => new Agreements() { readAgb = true }))
                 .ReverseMap();
        }
    }
}
