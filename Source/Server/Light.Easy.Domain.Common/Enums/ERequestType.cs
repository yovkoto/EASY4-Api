using System;
using System.Collections.Generic;
using System.Text;

namespace Light.Easy.Domain.Common.Enums
{
    public enum ERequestType
    {
        undefined = 0,
        print = 1,
        activation = 2,
        validateAddress = 3,
        validatePayment = 4,
        checkAddress = 5,
        create = 6,
        checkAvailability = 7,
        checkMsisdn = 8,
        status = 9,
        statusRequest = 10,
        serviceAddress = 11,

        environment = 12,
        checkAvailabilitySingle = 13,
        checkBoni = 14,

        loadCustomer = 100,
        loadCustomerConsumption = 101,
        loadCustomerConsents = 102,
        loadCustomerEMailValidation = 103,
        loadCustomerGdpr = 104,
        loadCustomerPayment = 105,
        createCustomerProcess = 106,
        createCancellationProcess = 107,
        loadCustomerBookableTariffs = 108,
        loadCustomerBookedTariffs = 109,
        loadCustomerSimReplacement = 110,
        loadCustomerDocuments = 111, //old: loadCustomerEvn = 111,
        loadCustomerTopstop = 112,
        loadCustomerAutotop = 113,
        loadCustomerSingleTopup = 114,
        loadProfile = 115,
        loadAccount = 116,
        loadCustomerRefresh = 117,
        loadContact = 118,
        loadDealerCancellation = 119,
        loadCustomerContractData = 120,
        saveOrderPoducts = 121,
        getOrderDetail = 122,
        syncOrder = 123,

        loadCustomerSingleDocument = 124, /*new*/



        saveDraft = 200,
        getDrafts = 201,
        removeDraft = 202,
        loadDraft = 203,
        saveProfile = 204,
        saveAccount = 205,
        changePassword = 206,
        saveImei = 207,
        saveImeiList = 208,
        saveContact = 209,

        getContracts = 210,
        getMnpPortingStatus = 211,
        getMnpPortingStatusDetails = 212,
        getOrderProducts = 213,
        getOrdersList = 214,

        startApp = 220,


        getShopContacts = 250,
        setShopContact = 251,
        getContacts = 252,
        getContractDetails = 253,

        customerGroupGet = 300,
        customerGroupCreate = 301,
        customerGroupPartnerCardAdd = 302,
        customerChangeAddService = 303,
        customerChangeRemoveService = 304,
        customerChangeAddRemoveServices = 305,
        customerChangePayment = 306,
        customerChangeData = 307,
        customerChangePassword = 308,
        customerOrderSim = 309,
        customerGetCanellation = 310,
        customerSetCancellation = 311,
        customerUploadImei = 312,
        belatedPortation = 313,
        loadPortingStatus = 314,
        customerChangeAddCombi = 315,
        customerValidateEmail = 116,
        customerUpdateConsents = 317,
        customerPrintBEW = 318,
        customerValidateData = 319,
        contractSummaryPost = 320,
        deleteUser = 321,

        dealerGetCancellation = 500,
        dealerSetCancellation = 501,

        activateUser = 400,
        deactivateUser = 401,

        notify = 1000,
        defconChanged = 1001
    }
}
