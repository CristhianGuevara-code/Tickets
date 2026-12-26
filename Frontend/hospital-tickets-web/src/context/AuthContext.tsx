
import {
  createContext,
  useContext,
  useState,
  type ReactNode,
} from "react";

import authService, {
  type LoginRequest,
} from "../services/authService";

interface AuthUser {
  id: string;
  fullName: string;
  email: string;
  role: string;
  mustChangePassword: boolean;
}

interface AuthContextType {
  user: AuthUser | null;
  accessToken: string | null;
  isAuthenticated: boolean;
  login: (credentials: LoginRequest) => Promise<void>;
}

const AuthContext = createContext<AuthContextType | undefined>(
  undefined
);

interface AuthProviderProps {
  children: ReactNode;
}

export function AuthProvider({ children }: AuthProviderProps) {
  const [user, setUser] = useState<AuthUser | null>(null);
  const [accessToken, setAccessToken] = useState<string | null>(null);

  const login = async (credentials: LoginRequest) => {
    const response = await authService.login(credentials);

    setAccessToken(response.accessToken);

    setUser({
      id: response.userId,
      fullName: response.fullName,
      email: response.email,
      role: response.role,
      mustChangePassword: response.mustChangePassword,
    });
  };

  return (
    <AuthContext.Provider
      value={{
        user,
        accessToken,
        isAuthenticated: user !== null && accessToken !== null,
        login,
      }}
    >
      {children}
    </AuthContext.Provider>
  );
}

export function useAuth() {
  const context = useContext(AuthContext);

  if (!context) {
    throw new Error(
      "useAuth debe utilizarse dentro de un AuthProvider."
    );
  }

  return context;
}
