#include <iostream>
#include <cstdlib>
#include <string>

#include <WinSock2.h> // work system socket
#include <WS2tcpip.h> // work topology tcp/ip

#pragma comment(lib, "Ws2_32.lib") // system dll from worked socket

auto main() -> int {
    //std::cout << "Hello World!\n";
    //system("pause");
    WSADATA ws_data;
    if (!WSAStartup(MAKEWORD(2, 2), &ws_data)) { std::cout << "Initialization socket...\t\tcompleted\n"; }
    else {
        std::cout << "Initialization socket...\t\terror\t" << WSAGetLastError() << '\n';
        system("pause");
        return EXIT_FAILURE;
    }
    SOCKET client_socket = socket(AF_INET, SOCK_STREAM, 0);
    if (client_socket == INVALID_SOCKET) {
        std::cout << "Creating socket client...\t\tError=t" << WSAGetLastError() << '\n';
        closesocket(client_socket);
        WSACleanup();
        system("pause");
        return EXIT_FAILURE;
    }
    else {
        std::cout << "Creating socket client...\t\tComplete\n";
    }

    sockaddr_in server_info;
    SecureZeroMemory(&server_info, sizeof(server_info));
    server_info.sin_family = AF_INET;
    inet_pton(AF_INET, "127.0.0.1", &server_info.sin_addr);
    server_info.sin_port = htons(47);

    std::cout << "Connection server...\t\t";
    if (!connect(client_socket, (sockaddr*)&server_info, sizeof(server_info))) { std::cout << "Completed" << '\n'; }
    else {
        std::cout << "Error!\t" << WSAGetLastError() << '\n';
        closesocket(client_socket);
        WSACleanup();
        system("pause");
        return EXIT_FAILURE;
    }
    system("pause");

    uint16_t buffer_size = 1024;
    std::string message;
    std::cout << "Enter message: ";
    std::getline(std::cin, message);
    message.resize(buffer_size);
    std::cout << "Sending message...\t\t";
    if (send(client_socket, message.c_str(), message.size(), 0) == SOCKET_ERROR) {
        std::cout << "Error\t" << WSAGetLastError() << '\n';
        closesocket(client_socket);
        WSACleanup();
        system("pause");
        return EXIT_FAILURE;
    }
    else {
        std::cout << "Completed" << '\n';
    }
    system("pause");
    closesocket(client_socket);
    WSACleanup();
    return EXIT_SUCCESS;
}
