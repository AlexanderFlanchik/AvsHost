import * as signalR from '@microsoft/signalr';
import AuthService from './auth-service';

export default class ChatAgentService {
    private connection?: signalR.HubConnection;
    private readonly agentChatMessage = "onMessageReceived";
    private readonly onUploadCompletedMessage = "onUploadCompleted";

    constructor(private authService: AuthService) {}

    public subscribe(handler: (data: any) => void): void {
        if (!this.connection) {
            this.init();
        }

        this.connection!.on(this.agentChatMessage, handler);
    }

    public subscribeUploadCompleted(handler: (data: any) => void): void {
        if (!this.connection) {
            this.init();
        }

        this.connection!.on(this.onUploadCompletedMessage, handler);
    }

    public unSubscribeAll(): void {
        if (!this.connection) {
            console.log('No connection');
            return;
        }

        this.connection.off(this.agentChatMessage);
        this.connection.off(this.onUploadCompletedMessage);
    }

    private init(): void {
        this.connection = new signalR.HubConnectionBuilder()
        //@ts-ignore
            .withUrl("/chat-agent", { accessTokenFactory: () => this.authService.getToken() })
            .withAutomaticReconnect()
            .build();

        this.connection.start().then(() => console.log('Chat agent initialized.')).catch(err => console.log(err));
    }
}
