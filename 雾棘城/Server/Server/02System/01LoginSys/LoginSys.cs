using PEProtocol;

public class LoginSys {
    private static LoginSys instance = null;
    public static LoginSys Instance {
        get {
            if (instance == null) {
                instance = new LoginSys();
            }
            return instance;
        }
    }
    private CacheSvc cacheSvc = null;
    private TimerSvc timerSvc = null;

    public void Init() {
        cacheSvc = CacheSvc.Instance;
        timerSvc = TimerSvc.Instance;
        PECommon.Log("LoginSys Init Done.");
    }

    public void ReqLogin(MsgPack pack) {
        ReqLogin data = pack.msg.reqLogin;
        GameMsg msg = new GameMsg {
            cmd = (int)CMD.RspLogin
        };
        if (cacheSvc.IsAcctOnLine(data.acct)) {
            msg.err = (int)ErrorCode.AcctIsOnline;
        }
        else {
            PlayerData pd = cacheSvc.GetPlayerData(data.acct, data.pass);
            if (pd == null) {
                msg.err = (int)ErrorCode.WrongPass;
            }
            else {
                int power = pd.power;
                long now = timerSvc.GetNowTime();
                long milliseconds = now - pd.time;
                int addPower = (int)(milliseconds / (1000 * 60 * PECommon.PowerAddSpace)) * PECommon.PowerAddCount;
                if (addPower > 0) {
                    int powerMax = PECommon.GetPowerLimit(pd.lv);
                    if (pd.power < powerMax) {
                        pd.power += addPower;
                        if (pd.power > powerMax) {
                            pd.power = powerMax;
                        }
                    }
                }

                if (power != pd.power) {
                    cacheSvc.UpdatePlayerData(pd.id, pd);
                }

                msg.rspLogin = new RspLogin {
                    playerData = pd
                };
                cacheSvc.AcctOnline(data.acct, pack.session, pd);
            }
        }
        pack.session.SendMsg(msg);
    }

    public void ReqRename(MsgPack pack) {
        ReqRename data = pack.msg.reqRename;
        GameMsg msg = new GameMsg {
            cmd = (int)CMD.RspRename
        };

        if (cacheSvc.IsNameExist(data.name)) {
            msg.err = (int)ErrorCode.NameIsExist;
        }
        else {
            PlayerData playerData = cacheSvc.GetPlayerDataBySession(pack.session);
            playerData.name = data.name;
            if (!cacheSvc.UpdatePlayerData(playerData.id, playerData)) {
                msg.err = (int)ErrorCode.UpdateDBError;
            }
            else {
                msg.rspRename = new RspRename {
                    name = data.name
                };
            }
        }
        pack.session.SendMsg(msg);
    }

    public void ClearOfflineData(ServerSession session) {
        PlayerData pd = cacheSvc.GetPlayerDataBySession(session);
        if (pd != null) {
            pd.time = timerSvc.GetNowTime();
            if (!cacheSvc.UpdatePlayerData(pd.id, pd)) {
                PECommon.Log("Update offline time error", LogType.Error);
            }
            cacheSvc.AcctOffLine(session);
        }
    }
}
