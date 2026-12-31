import heroPhoto from './assets/home/room-hero.jpg'
import studioPhoto from './assets/home/room-studio.jpg'
import sharedPhoto from './assets/home/room-shared.jpg'
import quietPhoto from './assets/home/room-quiet.jpg'

export const housingPreview = {
  housingId: 'detail-preview',
  title: 'استوديو ديلوكس مفروش بالكامل — قرب بوابة الحرم الجديد',
  monthlyPrice: 950,
  maxMonthlyPrice: 950,
  coverImageUrl: quietPhoto,
  isPreview: true,
  generalAddress: 'رفيديا، نابلس — شارع الجامعة',
  universityName: 'جامعة النجاح الوطنية',
  genderType: 1,
  isVerified: true,
  verifiedDate: '3 كانون الأول 2026',
  walkingMinutesToUniversity: 4,
  availableSpots: 5,
  amenities: ['فواتير', 'إنترنت', 'مي'],
  photos: [
    [quietPhoto, 'الغرفة الرئيسية — إضاءة طبيعية'],
    [sharedPhoto, 'مطبخ مجهّز'],
    [studioPhoto, 'حمام خاص'],
    [heroPhoto, 'زاوية دراسة'],
    [sharedPhoto, 'إطلالة خارجية'],
  ],
  facts: [['سنة البناء', '2012'], ['المساحة الإجمالية', '200 م²'], ['رقم الطابق', '5'], ['عدد الغرف', '4'], ['عدد الحمامات', '3'], ['غرف المعيشة', '1']],
  building: [['عدد طوابق العمارة', '6'], ['عدد الشقق بالعمارة', '3'], ['سنة البناء', '2012']],
  buildingFeatures: ['مصعد', 'موقف سيارات', 'خدمة أمن'],
  rooms: [
    { spots: 2, capacity: 4, closets: 1, monthlyPrice: 950 },
    { spots: 3, capacity: 4, closets: 1, monthlyPrice: 950 },
    { spots: 0, capacity: 4, closets: 1, monthlyPrice: 950 },
    { spots: 1, capacity: 4, closets: 1, monthlyPrice: 950 },
  ],
  generalFeatures: ['ماء', 'إنترنت', 'نظام تكييف', 'شاشة تلفاز', 'برندة', 'كهرباء', 'بويلر', 'تدفئة', 'مقاعد جلوس'],
  kitchenFeatures: ['ثلاجة', 'غسالة', 'فرن كهربائي', 'مايكروويف', 'طباخ غاز', 'توستر', 'طاولة وسط'],
  houseRules: 'السعر ما بشمل الكهرباء. الهدوء مطلوب بعد 11 مساءً. التأمين مسترد عند تسليم السكن.',
  nearby: [['مقهى الحرم للدراسة', 2], ['مكتبة ومركز طباعة النجاح', 3], ['سوبرماركت الوفاء', 3], ['صيدلية الشفاء التعاونية', 5]],
  ownerName: 'أبو محمد الخليلي',
}
