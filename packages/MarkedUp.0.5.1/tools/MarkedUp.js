/*!
* This file is meant to to be used within WinJS projects in order to ease the use of the MarkedUp SDK
**/

var MK = (function (mk) {

    "use strict";

    var client = mk.AnalyticClient;

    //error helper
    function serializeError(error) {

        if (!error) {

            //we got a null error object
            return null;

        }

        if (error instanceof TypeError) {

            //we got a type error likely a null reference exception
            var ex = new mk.MKLog();
            ex.message = error.message;
            ex.errorMessage = error.message;
            ex.errorStackTrace = JSON.stringify(error);

            return ex;

        }

        if (error && error.status && error.readyState) {

            //we probaly got a network request object
            var ex = new mk.MKLog();
            ex.message = "Network Request with HTTP code " + error.status;
            ex.errorMessage = ex.message;
            ex.errorStackTrace = JSON.stringify(error);

            return ex;
        }

        //we got an object of indeterminate origin
        var ex = new mk.MKLog();
        ex.message = error.message || "Recived a JavaScript Object (see stack trace for object JSON)";
        ex.errorMessage = error.message;
        ex.errorStackTrace = JSON.stringify(error);
    }

    function createLog(level, message, error) {

        var log;

        if (error) {

            //use helper to create log
            log = serializeError(error) || new mk.MKLog();
            log.level = level;
            log.message = message;
            return log;

        } else {

            //we'll do it manually
            log = new mk.MKLog();
            log.level = level;
            log.message = message;
            return log;

        }

    }

    //return object
    return {

        initalize: function (apiKey) {

            client.initialize(apiKey);

        },

        trace: function (message, error) {

            var log = createLog(mk.LogLevel.trace, message, error);
            client.log(log);

        },

        info: function (message, error) {

            var log = createLog(mk.LogLevel.info, message, error);
            client.log(log);

        },

        error: function (message, error) {

            var log = createLog(mk.LogLevel.error, message, error);
            client.log(log);

        },

        fatal: function (message, error) {

            var log = createLog(mk.LogLevel.fatal, message, error);
            client.log(log);

        },

        appStart: function () {

            client.appStart();

        },

        appSuspend: function () {

            client.appSuspend();

        },

        appExit: function () {

            client.appExit();

        },

        appResume: function () {

            client.appResume();

        },

        startSession: function () {

            client.startSession();

        },

        endSession: function () {

            client.endSession();

        },

        enterPage: function (page) {

            client.enterPage(page);

        },

        exitPage: function (page) {

            client.exitPage(page);

        },

        orientationChange: function (page, orientation) {

            client.orientationChanged(page, orientation);

        },

        inputFieldSelected: function (page, name) {

            client.inputFieldSelected(page, name);

        },

        inputFieldUnselected: function (page, name) {

            client.inputFieldUnselected(page, name);

        },

        inputFieldTextEntered: function (page, name) {

            client.inputFieldTextEntered(page, name);

        },

        inputFormSubmitted: function (page, name) {

            client.inputFormSubmitted(page, name);

        },

    };

}(MarkedUp));