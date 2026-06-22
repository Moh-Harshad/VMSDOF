<%@ Control Language="VB" AutoEventWireup="false" CodeFile="VisitHeader.ascx.vb"
    Inherits="UserControls_VisitHeader" %>
<div class="Svpanelheadervisit">
    <div class="row ">
        <div class="center-block">
            <div class="col-md-12 ">
                <asp:Panel ID="pnlApp" runat="server">
                    <div class="panel-heading table-bordered seashellBG" style="border-bottom: 1px solid #ccc;
                        border-radius: 8px;">
                        <div class="row border_dot_bottom">
                            <div class="col-md-4">
                                <div class="clearfix">
                                    <div class="pull-left r-data">
                                        <asp:Label ID="lblAppNoTitle" runat="server" meta:resourcekey="lblAppNoTitle"></asp:Label>
                                    </div>
                                    <div class="pull-right r-answer">
                                        <asp:Label ID="lblAppNo" runat="server" SkinID="bold"></asp:Label>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-4">
                                 <div class="clearfix">
                                    <div class="pull-left r-data">
                                        <asp:Label ID="lblAppDateTitle" runat="server" meta:resourcekey="lblAppDateTitle"></asp:Label>
                                    </div>
                                    <div class="pull-right r-answer">
                                        <asp:Label ID="lblAppDate" runat="server"></asp:Label>
                                    </div>
                                </div>
                                
                            </div>
                            <div class="col-md-4">
                                <div class="clearfix">
                                <div class="pull-left r-data">
                                    <asp:Label ID="lblAppStatusTitle" runat="server" meta:resourcekey="lblAppStatusTitle"></asp:Label>
                                </div>
                                <div class="pull-right r-answer">
                                    <asp:Label ID="lblAppStatus" runat="server" meta:resourcekey="lblAppStatus"></asp:Label>
                                </div>
                             </div>
                             
                            </div>
                        </div>
                        <div class="row border_dot_bottom">
                            <div class="col-md-4">
                                      <div class="clearfix">
                                <div class="pull-left r-data">
                                    <asp:Label ID="lblHostTitle" runat="server" meta:resourcekey="lblHostTitle"></asp:Label>
                                </div>
                                <div class="pull-right r-answer">
                                    <asp:Label ID="lblHost" runat="server"></asp:Label>
                                </div>
                            </div>
                            </div>
                            <div class="col-md-4">
                                 <div class="clearfix">
                                    <div class="pull-left r-data">
                                        <asp:Label ID="lblSectionTitle" runat="server" Text="<%$Resources:Strings, Function %>"></asp:Label>
                                    </div>
                                    <div class="pull-right r-answer">
                                        <asp:Label ID="lblSection" runat="server"></asp:Label>
                                    </div>
                                  </div>
                            </div>
                            <div class="col-md-4">
                                <div class="clearfix">
                                <div class="pull-left r-data">
                                    <asp:Label ID="lblDepartmentTitle" runat="server" Text="<%$Resources:Strings, Division %>"></asp:Label>
                                </div>
                                <div class="pull-right r-answer">
                                    <asp:Label ID="lblDepartment" runat="server"></asp:Label>
                                </div>
                                </div>
                            </div>
                        </div>
                        <div class="row ">
                            <div class="col-md-4">
                                 <div class="clearfix">
                                    <div class="pull-left r-data">
                                        <asp:Label ID="lblBuilding" runat="server" meta:resourcekey="lblBuilding"></asp:Label>
                                    </div>
                                    <div class="pull-right r-answer">
                                        <asp:Label ID="lblBuildingText" runat="server"></asp:Label>
                                    </div>
                                 </div>
                            </div>
                            <div class="col-md-4">
                                <div class="clearfix">
                                    <div class="pull-left r-data">
                                        <asp:Label ID="lblFloor" runat="server" meta:resourcekey="lblFloor"></asp:Label>
                                    </div>
                                    <div class="pull-right r-answer">
                                        <asp:Label ID="lblFloorText" runat="server"></asp:Label>
                                    </div>
                                </div>
                            </div>
                            <div class="col-md-4">
                                <div class="clearfix">
                                    <div class="pull-left r-data">
                                        <asp:Label ID="lblRoom" runat="server" meta:resourcekey="lblRoom"></asp:Label>
                                    </div>
                                    <div class="pull-right r-answer">
                                        <asp:Label ID="lblRoomText" runat="server"></asp:Label>
                                    </div>
                                </div>
                            </div>
                        </div>
                    </div>
                </asp:Panel>
            </div>
            <div class="btn_close12">
                <asp:HyperLink ID="btnBack" runat="server">
                    <img src="../Images/Cancelo.png" runat="server" id="lnkBack" />
                </asp:HyperLink>               
            </div>
        </div>
    </div>
</div>
