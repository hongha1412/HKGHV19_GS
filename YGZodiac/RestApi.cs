//using Grapevine.Interfaces.Server;
//using Grapevine.Server;
//using Grapevine.Server.Attributes;
//using Grapevine.Shared;
//using RxjhServer;
//using RxjhServer.RxjhServer;
//using System;
//using System.Collections.Generic;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;
//using YulgangServer.RxjhServer.YGZodiac;
//using YulgangServer.RxjhServer.YGZodiac.DAO;

//namespace YulgangServer.RxjhServer.YGZodiac
//{
//    [RestResource]
//    public class RestApi
//    {
//        [RestRoute(HttpMethod = HttpMethod.GET, PathInfo = "/exchange")]
//        public IHttpContext MeFirst(IHttpContext context)
//        {
//            int idGift;
//            int outitem;
//            var codeResult = "";
//            CommonMethod common = new CommonMethod();
//            var userName = context.Request.QueryString["id"];
//            var userChar = context.Request.QueryString["chars"];
//            var eventID = context.Request.QueryString["evid"];
//            int.TryParse(context.Request.QueryString["gift"], out idGift);
//            byte[] bytes;
//            context.Response.ContentType = ContentType.TEXT;
//            context.Response.AddHeader("Access-Control-Allow-Origin", "*");
//            //get user dang online
//            var vplayer = World.allConnectedChars.Values.Where(m => m.Userid.ToLower().Equals(userName.ToLower()) && m.UserName.Equals(userChar)).FirstOrDefault();
//            if (vplayer == null)
//            {
//                //bytes = Encoding.UTF8.GetBytes("Ten dang nhap/ ten nhan vat khong hop le hoac dang offline!");
//                context.Response.SendResponse("Ten dang nhap/ ten nhan vat khong hop le hoac dang offline!");
//                return context;
//            }
//            var evModel = StaticValue.GetListYZGiftEvent().Where(m => m.ID.Equals(eventID)).FirstOrDefault();
//            if (evModel != null)
//            {
//                var giftModel = evModel.ListGiftPoint.Where(m => m.ID == idGift).FirstOrDefault();
//                if (giftModel != null)
//                {
//                    var countChange = common.GetCountChange(vplayer, eventID, giftModel.ID);
//                    if (giftModel.MaxChange > 0 && countChange >= giftModel.MaxChange)//Kiem tra so lan doi qua
//                    {
//                        codeResult = "Ban da doi qua so lan quy dinh!";
//                        vplayer.GameMessage("Event: Baòn ðaÞ ðôÒi quaì sôì lâÌn quy ðiònh!", 10);
//                        //bytes = Encoding.UTF8.GetBytes(codeResult);
//                        context.Response.SendResponse("Ban da doi qua so lan quy dinh!");
//                        return context;
//                    }

//                    var type = giftModel.Type.Value;
//                    var soLuong = giftModel.SoLuong.Value;

//                    if (!common.CheckDiemDoi(vplayer, eventID, giftModel.Point.Value))
//                    {
//                        codeResult = "Ban khong du diem de doi qua!";
//                        vplayer.GameMessage("Event: Baòn không ðuÒ sôì ðiêÒm ðêÒ ðôÒi quaÌ!", 10);
//                        //bytes = Encoding.UTF8.GetBytes(codeResult);
//                        context.Response.SendResponse("Ban khong du diem de doi qua!");
//                        return context;
//                    }

//                    //Thuc hien tru diem
//                    if (evModel.Type == 1)//Type =1 tru diem
//                    {
//                        var decrease = common.DecreasePointWhenExchange(vplayer, eventID, giftModel.Point.Value);
//                        if (!decrease.Equals(StaticValue.SUCCESS_VALUE_RESULT))
//                        {
//                            //bytes = Encoding.UTF8.GetBytes("Co loi xay ra khi doi item!");
//                            vplayer.GameMessage("Event: !" + decrease, 10);
//                            context.Response.SendResponse("Co loi xay ra khi doi item!");
//                            return context;
//                        }
//                    }
                    


//                    //Thuc hien gui do`
//                    switch (type)
//                    {
//                        case 1:// tang gold
//                            vplayer.Player_Money += soLuong;
//                            vplayer.GameMessage("Event: Baòn Nhâòn ðýõòc: " + soLuong + " gold", 7);
//                            vplayer.Update_Money_Weight();
//                            break;
//                        case 2:// tang vohuan
//                            vplayer.Player_WuXun += soLuong;
//                            vplayer.GameMessage("Event: Baòn Nhâòn ðýõòc: " + soLuong + " ðiêÒm voÞ huân", 7);
//                            vplayer.UpdatePowersAndStatus();
//                            break;
//                        case 3://tang @cash
//                            vplayer.FLD_RXPIONT += soLuong;
//                            vplayer.FLD_RXPIONTX += soLuong;
//                            vplayer.GameMessage("Event: Baòn nhâòn ðýõòc: +" + soLuong + " @CASH", 7);
//                            vplayer.Save_data_Rxpiont();
//                            break;
//                        case 4:// item ingame tu` database
//                            var IdItem = int.TryParse(giftModel.IDItem, out outitem);
//                            //Exchange Gift
//                            codeResult = common.SendItemDataBase(vplayer, outitem, soLuong, 0, 0);
//                            //end
//                            break;
//                        case 5: //ngoc  kct, hnt, item cuong hoa
//                            var giftitem = StaticValue.GetListYZGiftDetails().Where(m => m.IdGift.Equals(giftModel.ID)).ToList();
//                            for (int slIndex = 0; slIndex < soLuong; slIndex++)//Tang qua nhieu lan.. config
//                            {
//                                if (giftitem.Count > 0)
//                                {
//                                    int count = StaticValue.GetTotalNumber(giftModel.ID);
//                                    var empty_package = vplayer.EmptyPackageCount(vplayer);//lay so package trong
//                                    if (count > empty_package.Count)
//                                    {
//                                        context.Response.SendResponse("Tui do cua ban khong du cho trong!");
//                                        vplayer.GameMessage("Event: Tuìi ðôÌ cuÒa baòn không ðuÒ " + count + "chôÞ trôìng!", 10);
//                                        return context;
//                                    }
//                                    int a = 0;
//                                    for (int i = 0; i < giftitem.Count; i++)
//                                    {
//                                        var item = giftitem[i];
//                                        int num = 0;
//                                        if (item.ItemGop == true)//Item gop
//                                        {
//                                            num = empty_package[i];
//                                            vplayer.百宝AddItemOptions(item.IdItem.Value, num, item.SoLuong.Value, item.CuongHoa.Value, item.magic0.Value, item.magic1.Value, item.magic2.Value, item.magic3.Value, 0, 0, 0, item.Lock.Value, item.HSD.Value);
//                                            vplayer.GameMessage("Event: Baòn ðaÞ nhâòn ðýõòc môòt moìn quaÌ týÌ YGZodiac!");
//                                        }
//                                        else//item khong gop, thuc hien them tung item
//                                        {
//                                            for (int index = 0; index < item.SoLuong; index++)
//                                            {
//                                                num = empty_package[a];
//                                                vplayer.百宝AddItemOptions(item.IdItem.Value, num, 1, item.CuongHoa.Value, item.magic0.Value, item.magic1.Value, item.magic2.Value, item.magic3.Value, 0, 0, 0, item.Lock.Value, item.HSD.Value);
//                                                a++;
//                                            }

//                                        }
//                                    }
//                                    vplayer.GameMessage("Event: Baòn ðaÞ nhâòn ðýõòc môòt moìn quaÌ týÌ YGZodiac!");
//                                }
//                            }
//                            break;
//                    }
//                    //Thuc hien luu log doi qua
//                    common.SaveLogExchange(vplayer, eventID, giftModel.Point.Value * -1, giftModel.ID);
//                    context.Response.SendResponse(StaticValue.SUCCESS_VALUE_RESULT);
//                    return context;
//                }
//                else
//                {
//                    codeResult = "Co loi xay ra khi thuc hien doi qua!";
//                }
//            }
//            else
//            {
//                //bytes = Encoding.UTF8.GetBytes("Event khong ton tai!");
//                context.Response.SendResponse("Event khong ton tai!");
//                return context;
//            }
//            //bytes = Encoding.UTF8.GetBytes(codeResult);
//            context.Response.SendResponse(codeResult);
//            return context;
//        }


//        [RestRoute(HttpMethod = HttpMethod.GET, PathInfo = "/addcash")]
//        public IHttpContext AddCashOnline(IHttpContext context)
//        {
//            int outsoLuong;
//            CommonMethod common = new CommonMethod();
//            var userName = context.Request.QueryString["id"];
//            //var userChar = context.Request.QueryString["chars"];
//            var soLuong = context.Request.QueryString["sl"];
//            var check = int.TryParse(soLuong, out outsoLuong);
//            if (!check)
//            {
//                context.Response.SendResponse("So Luong khong hop le!");
//                return context;
//            }
//            //var modelP = World.allConnectedChars.Values.Where(m => m.Userid.Equals(userName)).ToList();
//            //if (modelP.Count > 1)
//            //{
//            //    context.Response.SendResponse("Du lieu khong hop le!");
//            //    return context;
//            //}
//            var vplayer = World.allConnectedChars.Values.Where(m => m.Userid.ToLower().Equals(userName.ToLower())).FirstOrDefault();
//            if (vplayer != null)
//            {
//                vplayer.FLD_RXPIONT += outsoLuong;
//                vplayer.FLD_RXPIONTX += outsoLuong;
//                vplayer.GameMessage("Event: Baòn nhâòn ðýõòc: +" + soLuong + " @CASH", 7);
//                vplayer.Save_data_Rxpiont();
//                logo.LogAddCash("YGZodiac thuc hien gui @Cash cho Account: " + userName + ", So luong @cash: " + outsoLuong);
//                context.Response.SendResponse("User dang ONLINE: Thuc hien gui @Cash thanh cong!");
//                return context;
//            }
//            else
//            {
//                var acc = new AccountCashDAO();
//                //Thuc hien luong tang qua offline
//                var rec = acc.AddCashOffline(userName, outsoLuong);
//                if (rec > 0)
//                {
//                    context.Response.SendResponse("User dang offline: Thuc hien gui @cash thanh cong!");
//                    return context;
//                }
//                else
//                {
//                    context.Response.SendResponse("Co loi xay ra khi thuc hien them @cash offline!");
//                    return context;
//                }
//            }
//        }

//        [RestRoute]
//        public IHttpContext HelloWorld(IHttpContext context)
//        {
//            byte[] bytes = Encoding.UTF8.GetBytes("Hello, world. from Yulgang Zodiac. hâhâ hí hí hê hễ hế hử hủ hữu 连接  在线");

//            //string someString = Encoding.UTF8.GetString(bytes);
//            context.Response.SendResponse("Hello, world. from Yulgang Zodiac. hâhâ hí hí hê hễ hế hử hủ hữu 连接  在线");
//            return context;
//        }
//    }
//}
