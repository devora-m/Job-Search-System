import { UserSetting } from './user-setting';

export interface CreateUserWithSettings {
    name: string;
    password: string;
    email: string;
    cvPath?: string;
    userSettings: UserSetting[];
}
