using Google.Protobuf;
using Google.Protobuf.Collections;
using Grpc.Core;
using Grpc.Core.Interceptors;
using Grpc.Net.Client;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GrpcMobileClient
{
    public class GrpcRepository
    {
        private readonly GrpcChannel _channel;
        private readonly Service1.Service1Client _service1Client;
        private readonly Service2.Service2Client _service2Client;
        public GrpcRepository()
        {
            _channel = GrpcChannel.ForAddress("https://localhost:7239/");
            _service1Client = new Service1.Service1Client(_channel.Intercept(new ClientInterceptor()));
            _service2Client = new Service2.Service2Client(_channel);
        }
        public async Task<ServerModel> ExecuteUnaryMethod()
        {
            ClientModel clientModel = new ClientModel() { Id = DateTime.Now.Second };
            clientModel.ClientData.Add(2);
            clientModel.ClientData.Add(3);
            clientModel.ClientData.Add(4);
            clientModel.Content = await ByteString.FromStreamAsync(new MemoryStream(new byte[] { 1, 2, 3, 4, 5, 56, 7, 8, 8 }));
            return await _service1Client.UnaryMethodAsync(clientModel);
        }
        public async Task<List<ServerModel>> ExecuteDuplexMethod()
        {
            ClientModel clientModel1 = new ClientModel() { Id = DateTime.Now.Minute };
            clientModel1.ClientData.Add(6);
            clientModel1.ClientData.Add(7);
            clientModel1.ClientData.Add(8);
            clientModel1.Content = await ByteString.FromStreamAsync(new MemoryStream(new byte[] {2,3,5,33,68,33,8,9,9,8,54,4}));
            ClientModel clientModel2 = new ClientModel() { Id = DateTime.Now.Hour };
            clientModel2.ClientData.Add(2);
            clientModel2.ClientData.Add(7);
            clientModel2.ClientData.Add(4);
            clientModel2.Content = await ByteString.FromStreamAsync(new MemoryStream(new byte[] { 3,4,5,6,7,88,77,6,5,4,4,44,4,}));
            using var asyncRes = _service1Client.DuplexMethod();
            await asyncRes.RequestStream.WriteAsync(clientModel1);
            List<ServerModel> serverModels = new List<ServerModel>(2);
            await foreach(var model in asyncRes.ResponseStream.ReadAllAsync())
            {
                serverModels.Add(model);
            }
            await asyncRes.RequestStream.WriteAsync(clientModel2);
            await asyncRes.RequestStream.CompleteAsync();
            return serverModels;
        }
        public async Task<ServerModel> ExecuteClientStreaming()
        {
            ClientModel clientModel1 = new ClientModel() { Id = DateTime.Now.Minute };
            clientModel1.ClientData.Add(6);
            clientModel1.ClientData.Add(7);
            clientModel1.ClientData.Add(8);
            clientModel1.Content = await ByteString.FromStreamAsync(new MemoryStream(new byte[] { 2, 3, 5, 33, 68, 33, 8, 9, 9, 8, 54, 4 }));
            using var asyncRes = _service2Client.ClientStreaming();
            await asyncRes.RequestStream.WriteAsync(clientModel1);
            var result = await asyncRes.ResponseAsync;
            clientModel1.Id++;
            await asyncRes.RequestStream.WriteAsync(clientModel1);
            await asyncRes.RequestStream.CompleteAsync();
            return result;
        }
        public async Task<List<ServerModel>> ExecuteServerStreaming()
        {
            ClientModel clientModel1 = new ClientModel() { Id = DateTime.Now.Minute };
            clientModel1.ClientData.Add(6);
            clientModel1.ClientData.Add(7);
            clientModel1.ClientData.Add(8);
            clientModel1.Content = await ByteString.FromStreamAsync(new MemoryStream(new byte[] { 2, 3, 5, 33, 68, 33, 8, 9, 9, 8, 54, 4 }));
            using var asyncRes = _service2Client.ServerStreaming(clientModel1);
            List<ServerModel> serverModels = new List<ServerModel>(2);
            await foreach(var model in asyncRes.ResponseStream.ReadAllAsync())
            {
                serverModels.Add(model);
            }
            return serverModels;
        }
    }
}
