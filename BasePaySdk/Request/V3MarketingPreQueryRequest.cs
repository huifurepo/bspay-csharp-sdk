using System;

namespace BasePaySdk.Request
{
    /**
     * 支付宝分期前置营销接口
     *
     * @author sdk-generator
     * @Description
     */
    public class V3MarketingPreQueryRequest : BaseRequest
    {

        /**
         * 汇付商户号
         */
        private string huifuId;
        /**
         * 请求日期
         */
        private string reqDate;
        /**
         * 请求流水号
         */
        private string reqSeqId;
        /**
         * 订单金额
         */
        private string transAmt;
        /**
         * 二级商户号
         */
        private string subMerId;
        /**
         * 支付宝用户ID
         */
        private string buyerId;

        public override string getFunctionCode() {
            return FunctionCodeEnum.V3_MARKETING_PRE_QUERY;
        }

        public V3MarketingPreQueryRequest() {
        }

        public V3MarketingPreQueryRequest(string huifuId, string reqDate, string reqSeqId, string transAmt, string subMerId, string buyerId) {
            this.huifuId = huifuId;
            this.reqDate = reqDate;
            this.reqSeqId = reqSeqId;
            this.transAmt = transAmt;
            this.subMerId = subMerId;
            this.buyerId = buyerId;
        }

        public string getHuifuId() {
            return huifuId;
        }

        public void setHuifuId(string huifuId) {
            this.huifuId = huifuId;
        }

        public string getReqDate() {
            return reqDate;
        }

        public void setReqDate(string reqDate) {
            this.reqDate = reqDate;
        }

        public string getReqSeqId() {
            return reqSeqId;
        }

        public void setReqSeqId(string reqSeqId) {
            this.reqSeqId = reqSeqId;
        }

        public string getTransAmt() {
            return transAmt;
        }

        public void setTransAmt(string transAmt) {
            this.transAmt = transAmt;
        }

        public string getSubMerId() {
            return subMerId;
        }

        public void setSubMerId(string subMerId) {
            this.subMerId = subMerId;
        }

        public string getBuyerId() {
            return buyerId;
        }

        public void setBuyerId(string buyerId) {
            this.buyerId = buyerId;
        }


    }
}
