import { UserSetting } from './user-setting';

export interface UpdateUserWithSettings {
    name: string;
    email: string;
    cvPath?: string;
    newPassword?: string;
    userSettings: UserSetting[];
}
