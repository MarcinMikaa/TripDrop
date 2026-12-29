import { useContext } from 'react';
import { AuthContext } from '../context/authContextInstance';

const useAuth = () => {
  const context = useContext(AuthContext);
  if (!context) {
    throw new Error('useAuth musi być użyty wewnątrz AuthProvider');
  }
  return context;
};

export default useAuth;
