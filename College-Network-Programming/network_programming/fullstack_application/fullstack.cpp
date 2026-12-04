
#include <iostream>
#include <string>
#include <cstdint>
#include <cstdlib>

#include <minwindef.h> // MAKEWORD
#include <WinSock2.h>
#include <WS2tcpip.h>
#include <Windows.h>
#include <winbase.h> // SecureZeroMemory

#pragma comment(lib, "Ws2_32.lib")

auto startServer() -> void {
    WSADATA ws_data;

    std::cout << "Initialization socket...\t\t";

    if (WSAStartup(MAKEWORD(2, 2), &ws_data) != 0) {
        std::cout << "Error: " << WSAGetLastError() << '\n';
        return;
    }

    std::cout << "Completed" << '\n';

    const SOCKET server_socket = socket(AF_INET, SOCK_STREAM, 0);

    if (INVALID_SOCKET == server_socket) {
      std::cout << "Error: " << WSAGetLastError() << '\n';
      WSACleanup();
      return;
    }

    sockaddr_in server_info{};
    SecureZeroMemory(&server_info, sizeof(server_info));
    server_info.sin_family = AF_INET;
    server_info.sin_port = htons(47);
    server_info.sin_addr.s_addr = htonl(INADDR_ANY);

    if (inet_pton(AF_INET, "127.0.0.1", &server_info.sin_addr) <= 0) {
        std::cout << "address translation error via inet_pton()" << '\n';
        closesocket(server_socket);
        WSACleanup();
        return;
    }

    if (bind(server_socket, (sockaddr*)&server_info, sizeof(server_info)) == SOCKET_ERROR) {
        std::cout << "Bind error: " << WSAGetLastError() << '\n';
        closesocket(server_socket);
        WSACleanup();
        return;
    }

    if (listen(server_socket, SOMAXCONN) == SOCKET_ERROR) {
        std::cout << "Listen error: " << WSAGetLastError() << '\n';
        closesocket(server_socket);
        WSACleanup();
        return;
    }

    std::cout << "Server is waiting for client...\n";

    sockaddr_in client_info{};
    ZeroMemory(&client_info, sizeof(client_info));
    int client_info_size = sizeof(client_info);

    while (true) {
        SOCKET connected_client_socket = accept(
            server_socket,
            (sockaddr*)&client_info,
            &client_info_size
        );

        if (INVALID_SOCKET == connected_client_socket) {
          std::cout << "Accept error: " << WSAGetLastError() << '\n';
          continue;
        }

        std::cout << "Client connected!" << '\n';

        std::string message(1024, '\n');

        int received_bytes = recv(connected_client_socket, message.data(), 1024, 0);

        if (received_bytes > 0) {
            message.resize(received_bytes);
            std::cout << "Received message: " << message << '\n';
        }
        else if (received_bytes == 0) {
            std::cout << "Client disconnected\n";
        }
        else {
            std::cout << "Receive error: " << WSAGetLastError() << '\n';
        }

        closesocket(connected_client_socket);
        break;
    }

    closesocket(server_socket);
    WSACleanup();

    std::cout << "Server stopped\n";
}

auto startClient() -> void {
    WSADATA ws_data;

    if (WSAStartup(MAKEWORD(2, 2), &ws_data) != 0) {
        std::cout << "WSAStartup error: " << WSAGetLastError() << '\n';
        return;
    }

    std::string server_ip;

    std::cout << "Enter server IP: ";
    std::cin >> server_ip;

    uint16_t server_port = 47;

    std::cout << "Enter server port: ";
    if (!(std::cin >> server_port)) {
        std::cout << "Invalid port\n";
        std::cin.clear();
        std::cin.ignore(1024, '\n');
        WSACleanup();
        return;
    }

    sockaddr_in server_info{};
    server_info.sin_family = AF_INET;
    server_info.sin_port = htons(server_port);

    if (inet_pton(AF_INET, server_ip.c_str(), &server_info.sin_addr) != 1) {
        std::cout << "Invalid IP address\n";
        WSACleanup();
        return;
    }

    SOCKET client_socket = INVALID_SOCKET;

    while (connect(client_socket, (SOCKADDR*)&server_info, sizeof(addrinfo)) == SOCKET_ERROR) {
        client_socket = socket(AF_INET, SOCK_STREAM, 0);

        if (INVALID_SOCKET == client_socket) {
          std::cout << "Socket error: " << WSAGetLastError() << '\n';
          WSACleanup();
          return;
        }

        if (connect(client_socket, (sockaddr*)&server_info, sizeof(server_info)) == 0) {
            std::cout << "Connected!\n";
            break;
        }

        std::cout << "Connection error: " << WSAGetLastError() << ". \nRetrying...\n";

        Sleep(1000);
    }

    std::string message;

    std::cout << "Enter message: ";
    std::getline(std::cin, message);

    if (message.size() > 1024) {
        message.resize(1024);
    }

    std::cout << "Sending message...\t\t";
    if (send(client_socket, message.c_str(), message.size(), 0) == SOCKET_ERROR) {
        std::cout << "Error\t" << WSAGetLastError() << '\n';
        closesocket(client_socket);
        WSACleanup();
        return;
    }
    else {
        std::cout << "Completed..." << '\n';
    }

    closesocket(client_socket);
    WSACleanup();
}

auto main() -> int {
    uint16_t answer = 0;

    while (answer != 3) {
        std::cout
            << "\n1. Server\n"
            << "2. Client\n"
            << "3. Exit\n"
            << ": ";

        if (!(std::cin >> answer)) {
            std::cin.clear();
            std::cin.ignore(1024, '\n');
            std::cout << "Invalid input\n";
            continue;
        }

        switch (answer) {
        case 1:
            startServer();
            break;

        case 2:
            startClient();
            break;

        case 3:
            std::cout << "Program terminated\n";
            return EXIT_SUCCESS;

        default:
            std::cout << "Error answer\n";
            break;
        }
    }
}
