
#include <iostream>
#include <string>
#include <cstdint>
#include <cstdlib>

#include <WinSock2.h>
#include <Windows.h>
#include <WS2tcpip.h>
#include <conio.h>

#pragma comment(lib, "Ws2_32.lib")

auto startServer() -> void {
    WSADATA ws_data;

    std::cout << "Initialization socket...\t\t";

    if (WSAStartup(MAKEWORD(2, 2), &ws_data) != 0) {
        std::cout << "Error: " << WSAGetLastError() << '\n';
        return;
    }

    std::cout << "Socket Initialization Completed\n";

    const SOCKET server_socket = socket(AF_INET, SOCK_STREAM, 0);

    if (INVALID_SOCKET == server_socket) {
        std::cout << "Socket Error: " << WSAGetLastError() << '\n';
        WSACleanup();
        return;
    }

    std::wstring current_machine_hostname;
    std::wstring current_machine_ip;

    current_machine_hostname.resize(30);
    current_machine_ip.resize(46);

    DWORD hostname_size = 30;

    if (!GetComputerNameW(current_machine_hostname.data(), &hostname_size)) {
        std::cout << "GetComputerNameW error: " << GetLastError() << '\n';
        closesocket(server_socket);
        WSACleanup();
        return;
    }

    current_machine_hostname.resize(hostname_size);

    sockaddr_in current_machine_info;
    addrinfoW network_info;

    SecureZeroMemory(&current_machine_info, sizeof(current_machine_info));
    SecureZeroMemory(&network_info, sizeof(network_info));

    current_machine_info.sin_family = AF_INET;
    network_info.ai_family = AF_INET;
    network_info.ai_socktype = SOCK_STREAM;

    ADDRINFOW* host_network_interfaces = NULL;
    ADDRINFOW* current_interface = host_network_interfaces;

    int address_result = GetAddrInfoW(
        current_machine_hostname.c_str(),
        NULL,
        &network_info,
        &host_network_interfaces
    );

    if (address_result != 0) {
        std::cout << "GetAddrInfoW error: " << address_result << '\n';
        closesocket(server_socket);
        WSACleanup();
        return;
    }

    current_interface = host_network_interfaces;

    std::cout << "Available network interfaces:\n";

    int interface_index = 0;

    for (int i = 0; current_interface != NULL; i++) {
        if (current_interface->ai_family == AF_INET) {
            DWORD buffer_size = 46;

            if (WSAAddressToStringW(
                current_interface->ai_addr,
                static_cast<DWORD>(current_interface->ai_addrlen),
                NULL,
                current_machine_ip.data(),
                &buffer_size
            ) == 0) {
                std::wcout << i << L".\t" << current_machine_ip << '\n';
                interface_index++;
            }
            else {
                std::wcout << L"WSAAddressToStringW error: "
                    << WSAGetLastError() << '\n';
            }
        }

        current_interface = current_interface->ai_next;
    }

    std::wcout << L"Current machine hostname: "
        << current_machine_hostname << '\n';

    if (interface_index == 0) {
        std::cout << "No available IPv4 interfaces.\n";
    }

    std::wcout << L"\nWhich interface should be used? (-1 for localhost)\n >_: ";

    int16_t choice = 0;

    if (!(std::cin >> choice)) {
        std::cin.clear();
        std::cin.ignore(1024, '\n');

        std::cout << "Invalid input.\n";

        FreeAddrInfoW(host_network_interfaces);
        closesocket(server_socket);
        WSACleanup();
        return;
    }

    sockaddr_in server_info{};

    server_info.sin_family = AF_INET;
    server_info.sin_port = htons(47);

    if (choice == -1) {
        server_info.sin_addr.s_addr = htonl(INADDR_LOOPBACK);

        std::cout << "Using localhost: 127.0.0.1\n";
    }
    else if (choice >= 0) {
        current_interface = host_network_interfaces;

        int current_index = 0;
        bool interface_found = false;

        for (int i = 0; current_interface != NULL; i++) {
            if (current_interface->ai_family == AF_INET) {
                if (current_index == choice) {
                    DWORD buffer_size = 46;

                    if (WSAAddressToStringW(
                        current_interface->ai_addr,
                        static_cast<DWORD>(current_interface->ai_addrlen),
                        NULL,
                        current_machine_ip.data(),
                        &buffer_size
                    ) != 0) {
                        std::cout << "WSAAddressToStringW error: "
                            << WSAGetLastError() << '\n';
                        break;
                    }

                    interface_found = true;
                    break;
                }

                current_index++;
            }

            current_interface = current_interface->ai_next;
        }

        if (!interface_found) {
            std::cout << "Invalid interface selection.\n";

            FreeAddrInfoW(host_network_interfaces);
            closesocket(server_socket);
            WSACleanup();
            return;
        }

        if (InetPtonW(
            AF_INET,
            current_machine_ip.c_str(),
            &server_info.sin_addr
        ) != 1) {
            std::cout << "InetPtonW error.\n";

            FreeAddrInfoW(host_network_interfaces);
            closesocket(server_socket);
            WSACleanup();
            return;
        }

        std::wcout << L"Selected IP: " << current_machine_ip << '\n';
    }
    else {
        std::cout << "Invalid interface selection.\n";

        FreeAddrInfoW(host_network_interfaces);
        closesocket(server_socket);
        WSACleanup();
        return;
    }

    FreeAddrInfoW(host_network_interfaces);

    if (bind(
        server_socket,
        (sockaddr*)&server_info,
        sizeof(server_info)
    ) == SOCKET_ERROR) {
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

    u_long non_blocking = 1;

    if (ioctlsocket(server_socket, FIONBIO, &non_blocking) == SOCKET_ERROR) {
        std::cout << "Ioctlsocket error: " << WSAGetLastError() << '\n';

        closesocket(server_socket);
        WSACleanup();
        return;
    }

    std::cout << "\nServer is waiting for client...\n";
    std::cout << "Press any key to stop the server.\n";

    while (!_kbhit()) {
        sockaddr_in client_info{};
        int client_info_size = sizeof(client_info);

        SOCKET connected_client_socket = accept(
            server_socket,
            (sockaddr*)&client_info,
            &client_info_size
        );

        if (connected_client_socket == INVALID_SOCKET) {
            int error = WSAGetLastError();

            if (error == WSAEWOULDBLOCK) {
                Sleep(100);
                continue;
            }

            std::cout << "Accept error: " << error << '\n';
            break;
        }

        std::cout << "\nClient connected!\n";

        // Возвращаем подключённый сокет в блокирующий режим.
        u_long blocking = 0;

        if (ioctlsocket(
            connected_client_socket,
            FIONBIO,
            &blocking
        ) == SOCKET_ERROR) {
            std::cout << "Ioctlsocket error: "
                << WSAGetLastError() << '\n';

            closesocket(connected_client_socket);
            continue;
        }

        char buffer[1024]{};

        int received_bytes = recv(
            connected_client_socket,
            buffer,
            sizeof(buffer),
            0
        );

        if (received_bytes > 0) {
            std::string message(buffer, received_bytes);

            std::cout << "Received message: " << message << '\n';
        }
        else if (received_bytes == 0) {
            std::cout << "Client disconnected\n";
        }
        else {
            std::cout << "Receive error: " << WSAGetLastError() << '\n';
        }

        closesocket(connected_client_socket);
    }

    if (_kbhit()) {
        _getch();
    }

    closesocket(server_socket);
    WSACleanup();

    std::cout << "\nServer stopped\n";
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
        std::cin.clear();
        std::cin.ignore(1024, '\n');

        std::cout << "Invalid port.\n";

        WSACleanup();
        return;
    }

    sockaddr_in server_info{};

    server_info.sin_family = AF_INET;
    server_info.sin_port = htons(server_port);

    if (inet_pton(
        AF_INET,
        server_ip.c_str(),
        &server_info.sin_addr
    ) != 1) {
        std::cout << "Invalid IP address\n";
        WSACleanup();
        return;
    }

    SOCKET client_socket = INVALID_SOCKET;

    while (true) {
        client_socket = socket(AF_INET, SOCK_STREAM, 0);

        if (client_socket == INVALID_SOCKET) {
            std::cout << "Socket error: " << WSAGetLastError() << '\n';
            WSACleanup();
            return;
        }

        if (connect(
            client_socket,
            (sockaddr*)&server_info,
            sizeof(server_info)
        ) == 0) {
            std::cout << "Connected!\n";
            break;
        }

        std::cout << "Connection error: "
            << WSAGetLastError()
            << ". Retrying...\n";

        closesocket(client_socket);
        Sleep(1000);
    }

    std::string message;

    std::cin.ignore(1024, '\n');

    std::cout << "Enter message: ";
    std::getline(std::cin, message);

    if (message.empty()) {
        std::cout << "Message is empty. Exiting...\n";

        closesocket(client_socket);
        WSACleanup();
        return;
    }

    if (message.size() > 1024) {
        message.resize(1024);
    }

    std::cout << "Sending message...\t\t";

    size_t total_sent = 0;

    while (total_sent < message.size()) {
        int sent_bytes = send(
            client_socket,
            message.data() + total_sent,
            static_cast<int>(message.size() - total_sent),
            0
        );

        if (sent_bytes == SOCKET_ERROR || sent_bytes == 0) {
            std::cout << "Error: " << WSAGetLastError() << '\n';

            closesocket(client_socket);
            WSACleanup();
            return;
        }

        total_sent += sent_bytes;
    }

    std::cout << "Completed...\n";

    closesocket(client_socket);
    WSACleanup();
}

auto main() -> int {
    uint16_t answer = 0;

    while (answer != 3) {
        std::cout
            << "\n1.Server\n"
            << "2.Client\n"
            << "3.Exit\n"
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

    return EXIT_SUCCESS;
}