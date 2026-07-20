import { UserSetting } from './user-setting';
import { User } from './User';

export interface UserWithSettings {
    user: User;
    userSettings: UserSetting[];
}
