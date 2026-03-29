mergeInto(LibraryManager.library, {
    GGArcade_Init: function () {
        if (window.ggarcade) window.ggarcade.init();
    },

    GGArcade_ShowRewarded: function () {
        if (window.ggarcade && window.ggarcade.showRewardedAd) {
            var promise = window.ggarcade.showRewardedAd();
            promise.then(function (success) {
                SendMessage("GGArcade", "OnRewardedAdCompleted", success ? 1 : 0);
            });
        }
    },

    GGArcade_ShowAd: function () {
        if (window.ggarcade && window.ggarcade.showAd) window.ggarcade.showAd();
    },

    GGArcade_SaveData: function (key, dataJson) {
        if (window.ggarcade && window.ggarcade.saveData) {
            window.ggarcade.saveData(UTF8ToString(key), JSON.parse(UTF8ToString(dataJson)));
        }
    },

    GGArcade_LoadData: function (key) {
        if (window.ggarcade && window.ggarcade.loadData) {
            var data = window.ggarcade.loadData(UTF8ToString(key));
            // For simplicity we just log — expand with SendMessage if you need callback
            console.log("GGArcade loaded data for key:", UTF8ToString(key), data);
        }
    },

    GGArcade_GetPlayerId: function () {
        if (window.ggarcade && window.ggarcade.getPlayerId)
            return allocate(UTF8ToString(window.ggarcade.getPlayerId()), 'i8', ALLOC_NORMAL);
        return allocate(UTF8ToString("unknown_user"), 'i8', ALLOC_NORMAL);
    }
});